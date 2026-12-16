
window.ultimateLanguage = {
    get: function () {
        return localStorage.getItem("ultimate-language") || "ar";
    },

    set: function (language) {
        localStorage.setItem("ultimate-language", language);
    },

    apply: function (language) {
        const isArabic = language === "ar";

        document.documentElement.lang = isArabic ? "ar" : "fr";
        document.documentElement.dir = isArabic ? "rtl" : "ltr";

        document.body.dir = isArabic ? "rtl" : "ltr";
    }
};

window.ultimateCart = {
    get: function () {
        return localStorage.getItem("ultimate-panier");
    },

    set: function (json) {
        localStorage.setItem("ultimate-panier", json);
    }
};
