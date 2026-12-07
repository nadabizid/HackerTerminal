// =====================================================================
//  Hacker Terminal : le terminal dans le navigateur (partie de Nada)
//  Envoie chaque commande à POST /api/terminal et affiche la réponse.
// =====================================================================
(function () {
    const terminal = document.getElementById("terminal");
    const sortie = document.getElementById("sortie");
    const saisie = document.getElementById("saisie");
    const invite = document.getElementById("invite");
    const succes = document.getElementById("succes");
    const bit = document.getElementById("bitMessage");
    const compteurCommandes = document.getElementById("nbCommandes");
    const compteurIndices = document.getElementById("nbIndices");
    if (!terminal || !saisie) return;

    const missionId = terminal.dataset.missionId;
    const historique = [];        // commandes déjà tapées
    let positionHistorique = 0;   // position pour les flèches haut / bas
    let enAttente = false;        // évite d'envoyer 2 commandes en même temps
    let nbCommandes = 0;
    let nbIndices = 0;

    // ---------- Affichage ----------

    // Ajoute une ligne (toujours en textContent : jamais d'HTML venant du serveur)
    function afficher(texte, classe) {
        const ligne = document.createElement("div");
        ligne.className = "ligne" + (classe ? " " + classe : "");
        ligne.textContent = texte;
        sortie.appendChild(ligne);
        terminal.scrollTop = terminal.scrollHeight;
        return ligne;
    }

    // Affiche la commande tapée, avec l'invite en couleur
    function afficherCommande(commande) {
        const ligne = document.createElement("div");
        ligne.className = "ligne commande";
        const span = document.createElement("span");
        span.className = "ligne-invite";
        span.textContent = invite.textContent + " ";
        ligne.appendChild(span);
        ligne.appendChild(document.createTextNode(commande));
        sortie.appendChild(ligne);
    }

    // Texte lettre par lettre (message d'accueil)
    function ecrireLentement(texte, classe, vitesse) {
        return new Promise(resolve => {
            const ligne = afficher("", classe);
            let i = 0;
            const timer = setInterval(() => {
                ligne.textContent = texte.slice(0, ++i);
                terminal.scrollTop = terminal.scrollHeight;
                if (i >= texte.length) { clearInterval(timer); resolve(); }
            }, vitesse || 15);
        });
    }

    function mettreAJourInvite(chemin) {
        invite.textContent = "hacker@cybercorp:" + (chemin || "/") + "$";
    }

    // Bit, le robot, réagit à ce que fait le joueur
    function bitDit(message) {
        if (!bit) return;
        bit.innerHTML = message;          // messages écrits par nous uniquement (jamais du serveur)
        bit.style.animation = "none";
        void bit.offsetWidth;             // relance l'animation
        bit.style.animation = "";
    }

    // =================================================================
    //  PÉDAGOGIE : mode guidé, erreurs expliquées, mode explication
    // =================================================================
    const pedago = window.PEDAGO || { accueil: "", guide: [] };
    const guide = pedago.guide || [];
    let etapeGuide = 0;
    const listeEtapes = document.getElementById("guideEtapes");
    const compteurGuide = document.getElementById("guideCompteur");
    const breachProgress = document.getElementById("breachProgress");
    const caseExplication = document.getElementById("modeExplication");

    // Le choix "mode explication" est mémorisé dans le navigateur
    try {
        const memo = localStorage.getItem("ht-explication");
        if (memo !== null && caseExplication) caseExplication.checked = memo === "1";
    } catch (e) { }
    if (caseExplication) {
        caseExplication.addEventListener("change", () => {
            try { localStorage.setItem("ht-explication", caseExplication.checked ? "1" : "0"); } catch (e) { }
        });
    }

    // Affiche la liste des étapes du guide (✔ faite, ▶ en cours, • à venir)
    function dessinerGuide() {
        if (!listeEtapes) return;
        listeEtapes.innerHTML = "";
        guide.forEach((etape, i) => {
            const li = document.createElement("li");
            li.className = i < etapeGuide ? "faite" : i === etapeGuide ? "en-cours" : "a-venir";
            li.innerHTML = etape.texte;          // textes écrits par nous (ContenuPedagogique.cs)
            listeEtapes.appendChild(li);
        });
        if (compteurGuide) compteurGuide.textContent = Math.min(etapeGuide, guide.length) + "/" + guide.length;
        if (breachProgress && guide.length > 0) {
            breachProgress.style.width = Math.min(100, Math.round(etapeGuide * 100 / guide.length)) + "%";
        }
    }

    function guideActif() { return etapeGuide < guide.length; }

    // Vérifie si la commande valide l'étape en cours du guide
    function verifierGuide(commande, reponse) {
        if (!guideActif()) return false;
        const etape = guide[etapeGuide];
        const okCommande = !etape.commande || new RegExp(etape.commande, "i").test(commande.trim());
        const okChemin = !etape.chemin || reponse.chemin === etape.chemin;
        if (okCommande && okChemin) {
            etapeGuide++;
            dessinerGuide();
            return true;
        }
        return false;
    }

    function messageGuide() {
        if (guideActif()) return "Étape " + (etapeGuide + 1) + "/" + guide.length + " : " + guide[etapeGuide].texte;
        return "Guide terminé : tu peux continuer seul.";
    }

    const COMMANDES_CONNUES = ["help", "pwd", "ls", "cd", "cat", "grep", "find", "clear", "hint", "submit"];

    // Explique une erreur avec des mots simples (retourne null s'il n'y a pas d'erreur)
    function expliquerErreur(commande, reponse) {
        const morceaux = commande.trim().split(/\s+/);
        const nom = morceaux[0] || "";
        const nomMin = nom.toLowerCase();
        const sortie = reponse.sortie || "";
        const s = sortie.toLowerCase();

        if (s.includes("commande introuvable")) {
            if (nomMin === "dir") return "<b>dir</b> est une commande Windows. Sous Linux, on liste les fichiers avec <b>ls</b>.";
            if (nomMin === "cls") return "<b>cls</b>, c'est sous Windows. Sous Linux, on efface l'écran avec <b>clear</b>.";
            if (["type", "more", "less", "open"].includes(nomMin)) return "Pour lire un fichier sous Linux, on utilise <b>cat &lt;fichier&gt;</b>.";
            if (nomMin.startsWith("cd..")) return "Il manque un espace : écris <b>cd ..</b>";
            if (nomMin.startsWith("cd/")) return "Il manque un espace : écris <b>cd /</b> suivi du chemin.";
            if (/^ls-/.test(nomMin)) return "Il manque un espace entre la commande et l'option : écris <b>ls -a</b>.";
            if (["cp", "mv", "rm", "mkdir", "rmdir", "touch", "nano", "vim", "vi", "echo", "chmod"].includes(nomMin))
                return "<b>" + nomMin + "</b> existe sous Linux, mais ce terminal est en <b>lecture seule</b> : ici, on explore sans rien modifier.";
            if (nomMin === "sudo") return "Pas besoin de <b>sudo</b> ici : tu as déjà le droit de tout lire.";
            if (["exit", "quit", "logout"].includes(nomMin)) return "Pour quitter la mission, clique sur <b>Quitter</b> en haut à droite.";
            if (["man", "head", "tail", "wc", "tree", "history", "whoami", "less"].includes(nomMin))
                return "<b>" + nomMin + "</b> existe sous Linux, mais elle n'est pas encore disponible dans ce jeu. Tape <b>help</b> pour voir les commandes du jeu.";
            if (nom !== nomMin && COMMANDES_CONNUES.includes(nomMin))
                return "Linux fait la différence entre majuscules et minuscules : tape <b>" + nomMin + "</b> en minuscules.";
            return "Cette commande n'existe pas. Tape <b>help</b> pour voir la liste, ou relis la leçon à droite.";
        }
        if (s.includes("est un dossier"))
            return "C'est un <b>dossier</b>, pas un fichier : cat ne lit que les fichiers. Entre dedans avec <b>cd</b> ou regarde son contenu avec <b>ls</b>.";
        if (s.includes("n'est pas un dossier"))
            return "C'est un <b>fichier</b> : on ne peut pas entrer dedans avec cd. Lis-le avec <b>cat</b>.";
        if (s.includes("aucun fichier ou dossier"))
            return "Ce nom n'existe pas ici. Vérifie l'orthographe et les <b>majuscules</b> avec <b>ls</b>, ou utilise la touche <b>Tab</b> pour compléter.";
        if (s.includes("opérande manquant") || s.includes("usage"))
            return "Il manque quelque chose après <b>" + nomMin + "</b>. Regarde la syntaxe dans la leçon ou dans ta fiche mémo.";
        if (s.includes("refusé"))
            return "Ce n'est pas la bonne réponse. Relis bien le fichier : la réponse se trouve souvent juste après « : » ou « = ».";
        if (nomMin === "grep" && sortie.trim() === "") {
            return morceaux.includes("-i")
                ? "Aucune ligne trouvée, même sans tenir compte des majuscules. Es-tu dans le bon dossier ? Vérifie avec <b>pwd</b> et <b>ls</b>."
                : "Aucune ligne ne contient ce mot. Attention : grep fait la différence entre majuscules et minuscules (option <b>-i</b>).";
        }
        if (nomMin === "find" && sortie.trim() === "")
            return "Aucun fichier ne porte ce nom ici. Vérifie le nom, utilise l'étoile <b>*</b> comme joker, ou relance find depuis la racine (<b>cd</b> puis find).";
        return null;
    }

    // Explique ce que la commande vient de faire (mode explication)
    function expliquerCommande(commande, reponse) {
        const morceaux = commande.trim().split(/\s+/);
        const nom = (morceaux[0] || "").toLowerCase();
        const args = morceaux.slice(1);
        const chemin = reponse.chemin || "/";
        const lignes = (reponse.sortie || "").split("\n").filter(l => l.trim() !== "").length;

        switch (nom) {
            case "pwd": return "pwd t'indique ta position : tu es dans " + chemin + ".";
            case "ls":
                if (args.includes("-a")) return "ls -a montre tout, y compris les fichiers cachés (ceux qui commencent par un point).";
                if (lignes === 0) return "Ce dossier semble vide… ou il ne contient que des fichiers cachés (essaie ls -a).";
                return "ls a listé le contenu du dossier. Les noms qui finissent par / sont des dossiers, les autres sont des fichiers.";
            case "cd":
                if (args.length === 0) return "cd tout seul t'a ramené à la racine /.";
                if (args[0] === "..") return "cd .. t'a fait remonter d'un niveau : tu es maintenant dans " + chemin + ".";
                return "cd t'a déplacé : tu es maintenant dans " + chemin + " (regarde l'invite).";
            case "cat": return "cat a affiché le contenu du fichier " + (args[0] || "") + ".";
            case "grep":
                if (args.includes("-r")) return "grep -r a cherché dans tous les fichiers sous " + chemin + " : " + lignes + " ligne(s) trouvée(s), chacune avec le nom de son fichier.";
                return "grep a gardé seulement les lignes qui contiennent le mot cherché : " + lignes + " ligne(s)" + (args.includes("-i") ? ", sans tenir compte des majuscules." : ".");
            case "find": return "find a trouvé " + lignes + " résultat(s) sous " + chemin + ". Tu peux utiliser ces chemins directement avec cat ou grep.";
            case "help": return "Voici toutes les commandes du jeu. Chacune s'apprend dans une mission.";
            default: return null;
        }
    }

    // Réaction après chaque commande : guide, erreur expliquée, explication
    function reactionPedagogique(commande, reponse) {
        if (commande.trim() === "") return;
        const nom = commande.trim().split(/\s+/)[0].toLowerCase();

        if (reponse.missionReussie) { bitDit("<b>Mission réussie</b>, bravo agent !"); return; }
        if (reponse.indiceUtilise) { bitDit("Lis l'indice affiché dans le terminal. Chaque niveau d'indice coûte 20 XP."); return; }

        const erreur = expliquerErreur(commande, reponse);
        if (erreur) {
            afficherHtml("Bit : " + erreur, "explication erreur-expliquee");
            bitDit(erreur + (guideActif() ? "<br><br>" + messageGuide() : ""));
            return;
        }

        const avance = verifierGuide(commande, reponse);

        if (caseExplication && caseExplication.checked) {
            const explication = expliquerCommande(commande, reponse);
            if (explication) afficher("Astuce : " + explication, "explication");
        }

        if (guide.length > 0 && (avance || guideActif())) {
            bitDit((avance ? "Bien joué ! " : "") + messageGuide());
        } else if (nom === "cd") {
            bitDit("Répertoire modifié. Tape <b>ls</b> pour inspecter son contenu.");
        } else if (nom === "cat") {
            bitDit("Analyse bien la sortie : la valeur attendue suit souvent « : » ou « = ».");
        }
    }

    // Comme afficher(), mais pour nos propres messages qui contiennent du gras
    function afficherHtml(html, classe) {
        const ligne = document.createElement("div");
        ligne.className = "ligne" + (classe ? " " + classe : "");
        ligne.innerHTML = html;
        sortie.appendChild(ligne);
        terminal.scrollTop = terminal.scrollHeight;
    }

    // ---------- Envoi d'une commande ----------

    async function envoyer(commande) {
        afficherCommande(commande);

        if (commande.trim() !== "") {
            historique.push(commande);
            nbCommandes++;
            if (compteurCommandes) compteurCommandes.textContent = nbCommandes;
        }
        positionHistorique = historique.length;

        enAttente = true;
        saisie.disabled = true;

        try {
            const reponseHttp = await fetch("/api/terminal", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ commande: commande })
            });

            if (reponseHttp.status === 401) {
                afficher("Session expirée. Redirection vers la connexion...", "erreur");
                setTimeout(() => { window.location.href = "/Compte/Connexion"; }, 1500);
                return;
            }
            if (!reponseHttp.ok) {
                afficher("Erreur du serveur (" + reponseHttp.status + ").", "erreur");
                return;
            }

            // ATTENTION : le JSON est en camelCase (sortie, chemin, effacer...)
            const reponse = await reponseHttp.json();

            if (reponse.effacer) sortie.innerHTML = "";

            if (reponse.indiceUtilise) {
                nbIndices++;
                if (compteurIndices) compteurIndices.textContent = nbIndices;
            }

            if (reponse.sortie) {
                const t = reponse.sortie.toLowerCase();
                const classe = reponse.indiceUtilise ? "indice"
                             : reponse.missionReussie ? "ok"
                             : (t.includes("introuvable") || t.includes("aucun fichier") || t.includes("refusé") || t.includes("usage")) ? "erreur"
                             : "";
                afficher(reponse.sortie, classe);
            }

            mettreAJourInvite(reponse.chemin);
            reactionPedagogique(commande, reponse);

            if (reponse.missionReussie) missionReussie();
        } catch (e) {
            afficher("Connexion au serveur perdue.", "erreur");
        } finally {
            enAttente = false;
            if (succes.classList.contains("cache")) {
                saisie.disabled = false;
                saisie.focus();
            }
        }
    }

    // ---------- Autocomplétion (touche Tab) ----------

    async function completer() {
        try {
            const r = await fetch("/api/terminal/completion?ligne=" + encodeURIComponent(saisie.value));
            if (!r.ok) return;
            const resultat = await r.json();      // { ligne, options }
            if (resultat.options && resultat.options.length > 1) {
                // Plusieurs possibilités : on les affiche, comme un vrai terminal
                afficherCommande(saisie.value);
                afficher(resultat.options.join("  "), "systeme");
            }
            saisie.value = resultat.ligne;
            saisie.focus();
        } catch (e) {
            // pas grave : on ne complète simplement pas
        }
    }

    // ---------- Victoire + confettis ----------

    function missionReussie() {
        if (breachProgress) breachProgress.style.width = "100%";
        saisie.disabled = true;
        succes.classList.remove("cache");
        lancerConfettis();
        setTimeout(() => { window.location.href = "/Jeu/Reussite/" + missionId; }, 3500);
    }

    function lancerConfettis() {
        const canvas = document.getElementById("confettis");
        if (!canvas) return;
        const ctx = canvas.getContext("2d");
        canvas.width = window.innerWidth;
        canvas.height = window.innerHeight;
        const couleurs = ["#2563eb", "#0ea5e9", "#2ee59d", "#fbbf24", "#ffffff"];
        const morceaux = Array.from({ length: 160 }, () => ({
            x: Math.random() * canvas.width,
            y: -20 - Math.random() * canvas.height,
            taille: 6 + Math.random() * 8,
            vitesse: 2 + Math.random() * 4,
            angle: Math.random() * Math.PI,
            rotation: (Math.random() - 0.5) * 0.2,
            couleur: couleurs[Math.floor(Math.random() * couleurs.length)]
        }));
        (function dessiner() {
            ctx.clearRect(0, 0, canvas.width, canvas.height);
            morceaux.forEach(m => {
                m.y += m.vitesse;
                m.x += Math.sin(m.y / 30);
                m.angle += m.rotation;
                ctx.save();
                ctx.translate(m.x, m.y);
                ctx.rotate(m.angle);
                ctx.fillStyle = m.couleur;
                ctx.fillRect(-m.taille / 2, -m.taille / 4, m.taille, m.taille / 2);
                ctx.restore();
            });
            requestAnimationFrame(dessiner);
        })();
    }

    // ---------- Clavier ----------

    saisie.addEventListener("keydown", (e) => {
        if (e.key === "Enter") {
            e.preventDefault();
            if (enAttente) return;
            const commande = saisie.value;
            saisie.value = "";
            envoyer(commande);
        }
        else if (e.key === "Tab") {
            e.preventDefault();          // sinon le navigateur change de champ
            if (!enAttente) completer();
        }
        else if (e.key === "ArrowUp") {
            e.preventDefault();
            if (positionHistorique > 0) {
                positionHistorique--;
                saisie.value = historique[positionHistorique];
            }
        }
        else if (e.key === "ArrowDown") {
            e.preventDefault();
            if (positionHistorique < historique.length - 1) {
                positionHistorique++;
                saisie.value = historique[positionHistorique];
            } else {
                positionHistorique = historique.length;
                saisie.value = "";
            }
        }
        else if (e.key === "l" && e.ctrlKey) {
            e.preventDefault();       // Ctrl+L efface l'écran, comme un vrai terminal
            sortie.innerHTML = "";
        }
    });

    // Clic dans le terminal = curseur dans la saisie (sauf si on sélectionne du texte)
    terminal.addEventListener("click", () => {
        if (window.getSelection().toString() === "") saisie.focus();
    });

    // Boutons "commandes rapides" : écrivent la commande dans la saisie
    document.querySelectorAll(".raccourci").forEach(bouton => {
        bouton.addEventListener("click", () => {
            if (saisie.disabled) return;
            const cmd = bouton.dataset.cmd;
            if (cmd.endsWith(" ")) {
                saisie.value = cmd;          // l'argument reste à compléter
                saisie.focus();
            } else {
                saisie.value = "";
                envoyer(cmd);                // commande complète : on l'exécute
            }
        });
    });

    // ---------- Message d'accueil ----------

    (async function accueil() {
        saisie.disabled = true;
        await ecrireLentement("> Connexion au serveur CyberCorp...", "systeme", 18);
        await ecrireLentement("> Pare-feu contourné. Accès invité accordé.", "systeme", 18);
        await ecrireLentement("> Tape help pour voir tes commandes. Bonne chasse, agent !", "systeme", 18);
        afficher("");
        dessinerGuide();
        bitDit(pedago.accueil + (guide.length > 0 ? "<br><br>" + messageGuide() : ""));
        saisie.disabled = false;
        saisie.focus();
    })();
})();
