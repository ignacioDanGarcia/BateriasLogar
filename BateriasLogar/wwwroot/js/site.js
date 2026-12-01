(function () {
    var toggle = document.getElementById('nav-toggle');
    var nav = document.getElementById('primary-nav');
    var dropdownToggles = document.querySelectorAll('.site-nav__toggle');

    function closeDropdowns(except) {
        dropdownToggles.forEach(function (btn) {
            if (btn !== except) btn.setAttribute('aria-expanded', 'false');
        });
    }

    function setMenu(open) {
        nav.classList.toggle('is-open', open);
        toggle.setAttribute('aria-expanded', String(open));
        toggle.setAttribute('aria-label', open ? 'Cerrar menú' : 'Abrir menú');
        if (!open) closeDropdowns();
    }

    if (toggle && nav) {
        toggle.addEventListener('click', function () {
            setMenu(toggle.getAttribute('aria-expanded') !== 'true');
        });
    }

    dropdownToggles.forEach(function (btn) {
        btn.addEventListener('click', function () {
            var open = btn.getAttribute('aria-expanded') !== 'true';
            closeDropdowns(btn);
            btn.setAttribute('aria-expanded', String(open));
        });
    });

    document.addEventListener('keydown', function (e) {
        if (e.key !== 'Escape') return;
        var anyOpen = Array.prototype.some.call(dropdownToggles, function (b) {
            return b.getAttribute('aria-expanded') === 'true';
        });
        closeDropdowns();
        if (!anyOpen && toggle && toggle.getAttribute('aria-expanded') === 'true') {
            setMenu(false);
            toggle.focus();
        }
    });

    document.addEventListener('click', function (e) {
        if (!e.target.closest('.has-dropdown')) closeDropdowns();
    });
})();
