// =====================================================================
//  OMBRE-OS : horloge en temps réel dans la barre du moniteur
// =====================================================================
(function () {
    const horloge = document.getElementById("pcHorloge");
    if (!horloge) return;
    const majHorloge = () => {
        horloge.textContent = new Date().toLocaleTimeString("fr-FR", { hour12: false });
    };
    majHorloge();
    setInterval(majHorloge, 1000);
})();
