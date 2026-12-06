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

    function reactionBit(commande, reponse) {
        const nom = commande.trim().split(/\s+/)[0].toLowerCase();
        const texte = (reponse.sortie || "").toLowerCase();

        if (reponse.missionReussie) return bitDit("🎉 <b>INCROYABLE !</b> Tu es un vrai hacker !");
        if (reponse.indiceUtilise) return bitDit("Psst… lis bien l'indice en jaune 😉");
        if (texte.includes("refusé")) return bitDit("Raté ! Ce n'est pas la bonne réponse. Continue à fouiller 🔍");
        if (texte.includes("introuvable") || texte.includes("aucun fichier")) return bitDit("Oups, ça n'existe pas. Vérifie l'orthographe avec <b>ls</b> 👀");

        const conseils = {
            "help": "Voilà toutes tes armes ! Essaie <b>ls</b> pour commencer.",
            "ls": "Les noms qui finissent par <b>/</b> sont des dossiers. Entre dedans avec <b>cd</b> !",
            "cd": "Tu as bougé ! Tape <b>ls</b> pour voir ce qu'il y a ici.",
            "cat": "Lis bien… les secrets se cachent souvent dans les fichiers texte 📄",
            "pwd": "<b>pwd</b> te dit où tu es. Pratique pour ne pas te perdre !",
            "grep": "<b>grep</b> cherche un mot dans un fichier. Super pour les longs fichiers !",
            "find": "<b>find</b> retrouve un fichier par son nom, même très loin 🔎",
            "clear": "Écran tout propre ✨"
        };
        if (conseils[nom]) bitDit(conseils[nom]);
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
            reactionBit(commande, reponse);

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
        const couleurs = ["#00f0ff", "#ff2e97", "#39ff88", "#ffe14d", "#8b5cf6"];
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
        await ecrireLentement("> Pare-feu contourné. Accès invité accordé ✔", "systeme", 18);
        await ecrireLentement("> Tape help pour voir tes commandes. Bonne chasse, agent !", "systeme", 18);
        afficher("");
        saisie.disabled = false;
        saisie.focus();
    })();
})();
