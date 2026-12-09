// Loading Animation Functions

let currentSpinnerStyle = 1; // Default spinner style

/**
 * Show loading animation with customizable spinner
 * @param {string} message - Message to display (default: 'Processing...')
 * @param {number} spinnerType - Type of spinner: 1, 2, 3, or 4 (default: 1)
 * @param {string} subtext - Sub-text to display (default: 'Please wait')
 */
function showLoadingAnimation(message = 'Processing...', spinnerType = 1, subtext = 'Please wait') {
    currentSpinnerStyle = spinnerType;

    // Create overlay if not exists
    let overlay = document.getElementById('loadingOverlay');
    if (!overlay) {
        overlay = document.createElement('div');
        overlay.id = 'loadingOverlay';
        overlay.className = 'loading-overlay';
        overlay.innerHTML = getLoadingHTML();
        document.body.appendChild(overlay);
    }

    // Update text
    const textElement = document.getElementById('loadingText');
    const subtextElement = document.getElementById('loadingSubtext');
    if (textElement) {
        textElement.textContent = message;
    }
    if (subtextElement) {
        subtextElement.textContent = subtext;
    }

    // Show correct spinner
    updateSpinner(spinnerType);

    // Show overlay
    overlay.classList.add('show');
}

/**
 * Hide loading animation
 */
function hideLoadingAnimation() {
    const overlay = document.getElementById('loadingOverlay');
    if (overlay) {
        overlay.classList.remove('show');
        // Remove overlay after animation
        setTimeout(() => {
            overlay.remove();
        }, 300);
    }
}

/**
 * Show loading animation and auto-hide after delay
 */
function showLoadingAnimationAutoHide(message = 'Processing...', delay = 2000, spinnerType = 1, subtext = 'Please wait') {
    showLoadingAnimation(message, spinnerType, subtext);
    setTimeout(() => {
        hideLoadingAnimation();
    }, delay);
}

/**
 * Update spinner type
 */
function updateSpinner(spinnerType) {
    // Hide all spinners
    for (let i = 1; i <= 4; i++) {
        const spinner = document.getElementById('spinner' + i);
        if (spinner) {
            spinner.classList.remove('show');
        }
    }

    // Show selected spinner
    const selectedSpinner = document.getElementById('spinner' + spinnerType);
    if (selectedSpinner) {
        selectedSpinner.classList.add('show');
    }
}

/**
 * Generate loading HTML
 */
function getLoadingHTML() {
    return `
        <div class="loading-container">
            <div class="spinner spinner-1 show" id="spinner1">
                <!-- Rotating circle spinner -->
            </div>

            <div class="spinner spinner-2" id="spinner2">
                <div class="dot"></div>
                <div class="dot"></div>
                <div class="dot"></div>
            </div>

            <div class="spinner spinner-3" id="spinner3">
                <div class="bar"></div>
                <div class="bar"></div>
                <div class="bar"></div>
                <div class="bar"></div>
            </div>

            <div class="spinner spinner-4" id="spinner4">
                <!-- Double circle spinner -->
            </div>

            <div class="spinner spinner-checkmark" id="spinnerCheckmark">
                <div class="checkmark-circle">
                    <svg viewBox="0 0 50 50">
                        <polyline points="12 24 21 33 38 16"></polyline>
                    </svg>
                </div>
            </div>

            <div class="loading-text" id="loadingText">Processing...</div>
            <div class="loading-subtext" id="loadingSubtext">Please wait</div>
        </div>
    `;
}

/**
 * Handle form submission with loading animation
 */
function handleFormSubmit(event, message = 'Processing...', spinnerType = 1, subtext = 'Please wait') {
    const form = (event && (event.currentTarget || event.target) && (event.currentTarget || event.target).closest)
        ? (event.currentTarget || event.target).closest('form')
        : null;

    // If this form has username/password fields and they are empty: no spinner, no submit
    if (form && !validateCredentials(form)) {
        if (event && event.preventDefault) event.preventDefault();
        return false;
    }

    // Don't prevent default - let form submit
    showLoadingAnimation(message, spinnerType, subtext);
    return true;
}

/**
 * Returns true if the form has no username/password fields,
 * or if both are filled. Focuses the first empty field otherwise.
 */
function validateCredentials(form) {
    const isUsable = (el) => el && !el.disabled && el.type !== 'hidden';

    // Fields that must be filled: username/email, every password box,
    // and anything marked with the HTML "required" attribute
    const mustFill = new Set();

    form.querySelectorAll(
        'input[name="Username" i], input[name="UserName" i], input[name="Email" i], ' +
        '#Username, #username, #UserName, #Email, #email'
    ).forEach(el => mustFill.add(el));

    const passwordInputs = Array.from(form.querySelectorAll('input[type="password"]'));
    passwordInputs.forEach(el => mustFill.add(el));

    form.querySelectorAll('[required]').forEach(el => {
        if (el.type !== 'checkbox' && el.type !== 'radio') mustFill.add(el);
    });

    // Not a login/register-style form: nothing to validate
    if (mustFill.size === 0) return true;

    // Keep DOM order so focus goes to the first empty field
    const ordered = Array.from(form.elements).filter(el => mustFill.has(el) && isUsable(el));

    for (const el of ordered) {
        if (!el.value || !el.value.trim()) {
            hideLoadingAnimation();
            el.focus();
            return false;
        }
    }

    // Registration: password and confirm password must match
    if (passwordInputs.length >= 2 && passwordInputs[0].value !== passwordInputs[1].value) {
        hideLoadingAnimation();
        passwordInputs[1].focus();
        return false;
    }

    return true;
}

/**
 * Handle registration form submission
 */
document.addEventListener('DOMContentLoaded', function () {
    // Handle registration form
    const registerForm = document.querySelector('form[action*="Register"]') || document.getElementById('registerForm');
    if (registerForm) {
        registerForm.addEventListener('submit', function (e) {
            // Disable form submission to prevent double submit
            if (this.dataset.submitted) {
                e.preventDefault();
                return;
            }

            // If required fields are empty (or passwords don't match): no spinner, no submit
            if (!validateCredentials(this)) {
                e.preventDefault();
                delete this.dataset.submitted; // keep the form usable for the next attempt
                return;
            }

            this.dataset.submitted = 'true';
            showLoadingAnimation('Creating your account...', 1, 'Setting up your profile');
        });
    }

    // Handle login form
    const loginForm = document.querySelector('form[action*="Login"]') || document.getElementById('loginForm');
    if (loginForm) {
        loginForm.addEventListener('submit', function (e) {
            // Prevent double submit
            if (this.dataset.submitted) {
                e.preventDefault();
                return;
            }

            // If either field is empty: no spinner, no submit
            if (!validateCredentials(this)) {
                e.preventDefault();
                delete this.dataset.submitted; // keep the form usable for the next attempt
                return;
            }

            // Both fields filled: mark as submitted and show spinner
            this.dataset.submitted = 'true';
            showLoadingAnimation('Signing you in...', 2, 'Verifying credentials');
        });
    }
});

/**
 * Optional: Close loading on Escape key
 */
document.addEventListener('keydown', function (e) {
    if (e.key === 'Escape') {
        hideLoadingAnimation();
    }
});

/**
 * Optional: Fallback - hide loading if page hasn't loaded in 10 seconds
 * (indicates network issue or error)
 */
let loadingTimeout;
function resetLoadingTimeout() {
    clearTimeout(loadingTimeout);
    loadingTimeout = setTimeout(() => {
        hideLoadingAnimation();
        console.warn('Request timeout - loading animation auto-closed');
    }, 10000);
}

// Hook into page visibility to reset timeout
document.addEventListener('visibilitychange', function () {
    if (!document.hidden) {
        resetLoadingTimeout();
    }
});