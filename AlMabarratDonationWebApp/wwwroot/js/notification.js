document.addEventListener("DOMContentLoaded", () => {
    const sidebar = document.querySelector('.sidebar');
    const sidebarToggle = document.getElementById('sidebarToggle');
    const sidebarClose = document.getElementById('sidebarClose');

    if (sidebarToggle && sidebarClose && sidebar) {
        sidebarToggle.addEventListener('click', () => {
            sidebar.classList.add('active');
        });

        sidebarClose.addEventListener('click', () => {
            sidebar.classList.remove('active');
        });
    }


    window.toggleNotificationDropdown = function () {
        const dropdown = document.getElementById('notificationDropdown');
        dropdown.classList.toggle('hidden');
    }

    window.closeNotificationDropdown = function () {
        const dropdown = document.getElementById('notificationDropdown');
        dropdown.classList.add('hidden');
    }

    async function loadNotifications() {
        try {
            const response = await fetch('/Notification/GetMyNotifications');
            const notifications = await response.json();

            const badge = document.querySelector('.notification-badge');
            const list = document.getElementById('notificationList');
            list.innerHTML = '';

            const unreadNotifications = notifications.filter(n => !n.isRead);

            if (notifications.length > 0) {
                if (unreadNotifications.length > 0) {
                    badge.textContent = unreadNotifications.length;
                    badge.style.display = 'flex';
                } else {
                    badge.style.display = 'none';
                }

                notifications.forEach(n => {
                    const li = document.createElement('li');
                    li.classList.add(
                        'p-3',
                        'hover:bg-gray-100',
                        'cursor-pointer',
                        'border-b',
                        'border-gray-200',
                        'flex',
                        'justify-between',
                        'items-center'
                    );

                    if (!n.isRead) {
                        li.classList.add('bg-gray-100', 'font-semibold');
                    } else {
                        li.classList.add('bg-white');
                    }

                    li.addEventListener('click', async () => {
                        if (!n.isRead) {
                            const res = await fetch(`/Notification/MarkAsRead?notificationId=${n.notificationId}`, {
                                method: 'POST'
                            });

                            if (res.ok) {
                                n.isRead = true;
                                li.classList.remove('bg-gray-100', 'font-semibold');
                                li.classList.add('bg-white', 'font-normal');

                                li.style.backgroundColor = 'white';
                                li.style.fontWeight = 'normal';

                                const badge = document.querySelector('.notification-badge');
                                let count = parseInt(badge.textContent);
                                if (!isNaN(count) && count > 1) {
                                    badge.textContent = count - 1;
                                } else {
                                    badge.style.display = 'none';
                                }

                                setTimeout(() => {
                                    window.location.href = '/SponsorshipRequest/Index';
                                }, 100);
                            } else {
                                console.error('Failed to mark notification as read');
                            }
                        } else {
                            window.location.href = '/SponsorshipRequest/Index';
                        }
                    });

                    const span = document.createElement('span');
                    span.textContent = n.message;

                    const button = document.createElement('button');
                    button.innerHTML = '<i class="fas fa-check"></i>';
                    button.className = "ml-2 p-1 text-gray-500 hover:text-gray-700";
                    button.title = "Mark as Read";

                    button.addEventListener('click', async (event) => {
                        event.stopPropagation();
                        await markAsRead(n.notificationId, button);
                    });

                    li.appendChild(span);
                    li.appendChild(button);
                    list.appendChild(li);
                });
            } else {
                badge.style.display = 'none';
                const emptyLi = document.createElement('li');
                emptyLi.textContent = "No notifications";
                emptyLi.classList.add('p-3', 'text-center', 'text-gray-500');
                list.appendChild(emptyLi);
            }
        } catch (error) {
            console.error('Failed to load notifications:', error);
        }
    }

    async function markAsRead(notificationId, button) {
        try {
            const response = await fetch(`/Notification/MarkAsRead?notificationId=${notificationId}`, {
                method: 'POST'
            });

            if (response.ok) {
                const li = button.closest('li');
                li.style.transition = 'opacity 0.3s ease';
                li.style.opacity = '0';
                setTimeout(() => li.remove(), 300);

                setTimeout(() => {
                    const badge = document.querySelector('.notification-badge');
                    let currentCount = parseInt(badge.textContent);
                    if (!isNaN(currentCount) && currentCount > 1) {
                        badge.textContent = currentCount - 1;
                    } else {
                        badge.style.display = 'none';
                    }
                }, 350);
            } else {
                console.error('Failed to mark notification as read');
            }
        } catch (error) {
            console.error('Error marking notification as read:', error);
        }
    }

    // Initial load
    loadNotifications();
});
