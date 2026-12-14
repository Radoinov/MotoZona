// =========================================
// МотоЗона - JavaScript на сайта
// =========================================

document.addEventListener("DOMContentLoaded", function () {

    // 1. Потвърждение преди изтриване
    document.querySelectorAll("form.confirm-delete").forEach(function (form) {
        form.addEventListener("submit", function (e) {
            var text = form.getAttribute("data-confirm") || "Сигурни ли сте, че искате да изтриете този запис?";
            if (!confirm(text)) {
                e.preventDefault();
            }
        });
    });

    // 2. Пробегът се скрива, когато моторът е отбелязан като нов (админ панел)
    var isNew = document.getElementById("IsNew");
    var mileageGroup = document.getElementById("mileageGroup");
    if (isNew && mileageGroup) {
        var toggleMileage = function () {
            mileageGroup.style.display = isNew.checked ? "none" : "block";
        };
        isNew.addEventListener("change", toggleMileage);
        toggleMileage();
    }
});
