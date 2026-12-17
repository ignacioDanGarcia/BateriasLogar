(function () {
  "use strict";

  var toggle = document.getElementById("nav-toggle");
  var nav = document.getElementById("primary-nav");
  var dropdownToggles = document.querySelectorAll(".site-nav__toggle");
  var backToTop = document.querySelector(".back-to-top");

  function closeDropdowns(except) {
    dropdownToggles.forEach(function (button) {
      if (button !== except) button.setAttribute("aria-expanded", "false");
    });
  }

  function setMenu(open) {
    if (!toggle || !nav) return;
    nav.classList.toggle("is-open", open);
    toggle.setAttribute("aria-expanded", String(open));
    toggle.setAttribute("aria-label", open ? "Cerrar menú" : "Abrir menú");
    if (!open) closeDropdowns();
  }

  if (toggle && nav) {
    toggle.addEventListener("click", function () {
      setMenu(toggle.getAttribute("aria-expanded") !== "true");
    });
  }

  dropdownToggles.forEach(function (button) {
    button.addEventListener("click", function () {
      var open = button.getAttribute("aria-expanded") !== "true";
      closeDropdowns(button);
      button.setAttribute("aria-expanded", String(open));
    });
  });

  document.addEventListener("keydown", function (event) {
    if (event.key !== "Escape") return;
    var anyOpen = Array.prototype.some.call(dropdownToggles, function (button) {
      return button.getAttribute("aria-expanded") === "true";
    });
    closeDropdowns();
    if (!anyOpen && toggle && toggle.getAttribute("aria-expanded") === "true") {
      setMenu(false);
      toggle.focus();
    }
  });

  document.addEventListener("click", function (event) {
    if (!event.target.closest(".has-dropdown")) closeDropdowns();
  });

  if (backToTop) {
    window.addEventListener("scroll", function () {
      backToTop.classList.toggle("is-visible", window.scrollY > 600);
    }, { passive: true });
  }
})();