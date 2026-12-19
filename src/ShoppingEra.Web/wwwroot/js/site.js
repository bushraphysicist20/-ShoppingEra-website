/* ==========================================================================
   ShoppingEra — small progressive enhancements.
   No business logic lives here: prices, totals and validation are all
   calculated on the server. This file only improves the browsing experience.
   ========================================================================== */
(function () {
  "use strict";

  document.addEventListener("DOMContentLoaded", function () {
    initHeaderShadow();
    initAutoDismissAlerts();
    initQuantitySteppers();
    initPasswordToggles();
    initDemoAccountFill();
    initBootstrapTooltips();
    initSubmitFeedback();
    closeMobileNavOnNavigate();
  });

  /* Add a soft shadow to the sticky header once the page is scrolled. */
  function initHeaderShadow() {
    var header = document.querySelector(".se-header");
    if (!header) {
      return;
    }

    var update = function () {
      header.classList.toggle("is-scrolled", window.scrollY > 8);
    };

    update();
    window.addEventListener("scroll", update, { passive: true });
  }

  /* Success and error messages fade out on their own. */
  function initAutoDismissAlerts() {
    var alerts = document.querySelectorAll(".se-alert.alert-dismissible");
    alerts.forEach(function (alert) {
      window.setTimeout(function () {
        if (!alert.isConnected || !window.bootstrap) {
          return;
        }
        var instance = window.bootstrap.Alert.getOrCreateInstance(alert);
        instance.close();
      }, 6000);
    });
  }

  /* Plus/minus buttons that adjust the nearest quantity input. */
  function initQuantitySteppers() {
    var buttons = document.querySelectorAll("[data-qty-step]");
    buttons.forEach(function (button) {
      button.addEventListener("click", function () {
        var targetId = button.getAttribute("data-qty-target");
        var input = targetId ? document.getElementById(targetId) : null;
        if (!input) {
          return;
        }

        var step = parseInt(button.getAttribute("data-qty-step"), 10) || 0;
        var min = parseInt(input.getAttribute("min"), 10);
        var max = parseInt(input.getAttribute("max"), 10);
        var current = parseInt(input.value, 10);

        if (isNaN(current)) {
          current = isNaN(min) ? 1 : min;
        }
        if (isNaN(min)) {
          min = 1;
        }

        var next = current + step;
        if (!isNaN(max) && next > max) {
          next = max;
        }
        if (next < min) {
          next = min;
        }

        input.value = next;
        input.dispatchEvent(new Event("input", { bubbles: true }));
        input.dispatchEvent(new Event("change", { bubbles: true }));
      });
    });

    /* Keep typed values inside the allowed range when the field loses focus. */
    document.querySelectorAll(".se-qty-input").forEach(function (input) {
      input.addEventListener("blur", function () {
        var min = parseInt(input.getAttribute("min"), 10);
        var max = parseInt(input.getAttribute("max"), 10);
        var value = parseInt(input.value, 10);

        if (isNaN(min)) {
          min = 1;
        }
        if (isNaN(value) || value < min) {
          value = min;
        }
        if (!isNaN(max) && value > max) {
          value = max;
        }
        input.value = value;
      });
    });
  }

  /* Show / hide password fields on the sign-in and registration pages. */
  function initPasswordToggles() {
    var toggles = document.querySelectorAll("[data-password-target]");
    toggles.forEach(function (toggle) {
      toggle.addEventListener("click", function () {
        var targetId = toggle.getAttribute("data-password-target");
        var input = targetId ? document.getElementById(targetId) : null;
        if (!input) {
          return;
        }

        var show = input.type === "password";
        input.type = show ? "text" : "password";
        toggle.setAttribute("aria-pressed", show ? "true" : "false");
        toggle.setAttribute("aria-label", show ? "Hide password" : "Show password");

        var icon = toggle.querySelector("i");
        if (icon) {
          icon.classList.toggle("bi-eye", !show);
          icon.classList.toggle("bi-eye-slash", show);
        }
      });
    });
  }

  /* Fill the demo credentials on the login page without submitting the form. */
  function initDemoAccountFill() {
    var button = document.getElementById("use-demo-account");
    if (!button) {
      return;
    }

    button.addEventListener("click", function () {
      var email = document.getElementById("login-email");
      var password = document.getElementById("login-password");
      if (!email || !password) {
        return;
      }

      email.value = button.getAttribute("data-demo-email") || "";
      password.value = button.getAttribute("data-demo-password") || "";
      email.dispatchEvent(new Event("input", { bubbles: true }));
      password.dispatchEvent(new Event("input", { bubbles: true }));

      var submit = document.getElementById("login-submit");
      if (submit) {
        submit.focus();
      }
    });
  }

  /* Bootstrap tooltips are opt-in via data-bs-toggle="tooltip". */
  function initBootstrapTooltips() {
    if (!window.bootstrap || !window.bootstrap.Tooltip) {
      return;
    }

    document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(function (element) {
      window.bootstrap.Tooltip.getOrCreateInstance(element);
    });
  }

  /* Prevent accidental double clicks on order and add-to-cart submissions. */
  function initSubmitFeedback() {
    var forms = document.querySelectorAll("#add-to-cart-form, #checkout-form, #profile-form");
    forms.forEach(function (form) {
      form.addEventListener("submit", function () {
        var button = form.querySelector('button[type="submit"]');
        if (!button || button.disabled) {
          return;
        }
        button.dataset.originalHtml = button.innerHTML;
        button.disabled = true;
        button.innerHTML = '<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Working…';
      });
    });
  }

  /* Collapse the mobile menu after following an in-page link. */
  function closeMobileNavOnNavigate() {
    var collapseElement = document.getElementById("mainNav");
    if (!collapseElement || !window.bootstrap) {
      return;
    }

    collapseElement.querySelectorAll("a:not(.dropdown-toggle)").forEach(function (link) {
      link.addEventListener("click", function () {
        if (window.innerWidth >= 992) {
          return;
        }
        var instance = window.bootstrap.Collapse.getInstance(collapseElement);
        if (instance) {
          instance.hide();
        }
      });
    });
  }
})();
