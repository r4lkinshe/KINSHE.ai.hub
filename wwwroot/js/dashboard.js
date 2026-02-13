// Dashboard JavaScript - Touch & Mobile Support

(function() {
    'use strict';

    // Mobile menu toggle
    const setupMobileMenu = () => {
        const toggle = document.querySelector('.mobile-menu-toggle');
        const sidebar = document.querySelector('.dashboard-sidebar');
        const overlay = document.querySelector('.mobile-nav-overlay');

        if (!toggle || !sidebar || !overlay) return;

        const closeMobileMenu = () => {
            sidebar.classList.remove('mobile-active');
            overlay.classList.remove('active');
        };

        toggle.addEventListener('click', (e) => {
            e.stopPropagation();
            sidebar.classList.toggle('mobile-active');
            overlay.classList.toggle('active');
        });

        overlay.addEventListener('click', closeMobileMenu);

        // Close on nav item click (mobile)
        const navItems = sidebar.querySelectorAll('.nav-item');
        navItems.forEach(item => {
            item.addEventListener('click', () => {
                if (window.innerWidth <= 768) {
                    closeMobileMenu();
                }
            });
        });

        // Close on escape key
        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape') {
                closeMobileMenu();
            }
        });
    };

    // Auto-refresh dashboard
    const setupAutoRefresh = () => {
        const refreshInterval = 5 * 60 * 1000; // 5 minutes

        setInterval(() => {
            // Only refresh if page is visible
            if (document.visibilityState === 'visible') {
                console.log('Auto-refreshing dashboard...');
                window.location.reload();
            }
        }, refreshInterval);
    };

    // Toast notifications
    const showToast = (message, type = 'info') => {
        const toast = document.createElement('div');
        toast.className = `toast toast-${type}`;
        toast.textContent = message;
        toast.style.cssText = `
            position: fixed;
            bottom: 2rem;
            right: 2rem;
            padding: 1rem 1.5rem;
            background: ${type === 'error' ? '#ef4444' : type === 'success' ? '#10b981' : '#3b82f6'};
            color: white;
            border-radius: 8px;
            box-shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.1);
            z-index: 9999;
            animation: slideIn 0.3s ease;
        `;

        document.body.appendChild(toast);

        setTimeout(() => {
            toast.style.animation = 'slideOut 0.3s ease';
            setTimeout(() => toast.remove(), 300);
        }, 3000);
    };

    // Touch swipe for mobile navigation
    const setupSwipeGestures = () => {
        let touchStartX = 0;
        let touchEndX = 0;

        document.addEventListener('touchstart', e => {
            touchStartX = e.changedTouches[0].screenX;
        });

        document.addEventListener('touchend', e => {
            touchEndX = e.changedTouches[0].screenX;
            handleSwipe();
        });

        const handleSwipe = () => {
            const sidebar = document.querySelector('.dashboard-sidebar');
            const overlay = document.querySelector('.mobile-nav-overlay');
            if (!sidebar || !overlay) return;

            // Swipe right to open
            if (touchEndX > touchStartX + 50 && touchStartX < 50) {
                sidebar.classList.add('mobile-active');
                overlay.classList.add('active');
            }

            // Swipe left to close
            if (touchStartX > touchEndX + 50 && sidebar.classList.contains('mobile-active')) {
                sidebar.classList.remove('mobile-active');
                overlay.classList.remove('active');
            }
        };
    };

    // Pull to refresh (optional)
    const setupPullToRefresh = () => {
        let pullStart = 0;
        let pullChange = 0;
        const threshold = 80;

        const main = document.querySelector('.dashboard-main');
        if (!main) return;

        main.addEventListener('touchstart', e => {
            if (main.scrollTop === 0) {
                pullStart = e.touches[0].clientY;
            }
        });

        main.addEventListener('touchmove', e => {
            if (main.scrollTop === 0) {
                pullChange = e.touches[0].clientY - pullStart;
                if (pullChange > 0) {
                    e.preventDefault();
                    // Visual feedback here if desired
                }
            }
        });

        main.addEventListener('touchend', () => {
            if (pullChange > threshold) {
                showToast('Refreshing dashboard...', 'info');
                window.location.reload();
            }
            pullChange = 0;
        });
    };

    // Confirm dangerous actions
    const setupConfirmations = () => {
        const dangerButtons = document.querySelectorAll('[data-confirm]');
        dangerButtons.forEach(button => {
            button.addEventListener('click', (e) => {
                const message = button.dataset.confirm;
                if (!confirm(message)) {
                    e.preventDefault();
                    e.stopPropagation();
                }
            });
        });
    };

    // Network status indicator
    const setupNetworkStatus = () => {
        window.addEventListener('online', () => {
            showToast('Connection restored', 'success');
        });

        window.addEventListener('offline', () => {
            showToast('You are offline', 'error');
        });
    };

    // Copy to clipboard helper
    const setupCopyButtons = () => {
        document.addEventListener('click', (e) => {
            if (e.target.matches('[data-copy]')) {
                const text = e.target.dataset.copy;
                navigator.clipboard.writeText(text).then(() => {
                    showToast('Copied to clipboard', 'success');
                });
            }
        });
    };

    // Lazy load images
    const setupLazyLoading = () => {
        if ('IntersectionObserver' in window) {
            const imageObserver = new IntersectionObserver((entries) => {
                entries.forEach(entry => {
                    if (entry.isIntersecting) {
                        const img = entry.target;
                        img.src = img.dataset.src;
                        imageObserver.unobserve(img);
                    }
                });
            });

            document.querySelectorAll('img[data-src]').forEach(img => {
                imageObserver.observe(img);
            });
        }
    };

    // Keyboard shortcuts
    const setupKeyboardShortcuts = () => {
        document.addEventListener('keydown', (e) => {
            // Ctrl/Cmd + K: Quick search
            if ((e.ctrlKey || e.metaKey) && e.key === 'k') {
                e.preventDefault();
                // Open search modal
                console.log('Open search');
            }

            // Ctrl/Cmd + /: Show shortcuts
            if ((e.ctrlKey || e.metaKey) && e.key === '/') {
                e.preventDefault();
                // Show shortcuts modal
                console.log('Show shortcuts');
            }
        });
    };

    // Initialize all
    const init = () => {
        setupMobileMenu();
        setupAutoRefresh();
        setupSwipeGestures();
        // setupPullToRefresh(); // Optional
        setupConfirmations();
        setupNetworkStatus();
        setupCopyButtons();
        setupLazyLoading();
        setupKeyboardShortcuts();

        console.log('Kinshe AI Dashboard initialized');
    };

    // Run on DOM ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }

    // Expose toast function globally
    window.showToast = showToast;
})();

// CSS Animations
const style = document.createElement('style');
style.textContent = `
    @keyframes slideIn {
        from {
            transform: translateX(100%);
            opacity: 0;
        }
        to {
            transform: translateX(0);
            opacity: 1;
        }
    }

    @keyframes slideOut {
        from {
            transform: translateX(0);
            opacity: 1;
        }
        to {
            transform: translateX(100%);
            opacity: 0;
        }
    }
`;
document.head.appendChild(style);
