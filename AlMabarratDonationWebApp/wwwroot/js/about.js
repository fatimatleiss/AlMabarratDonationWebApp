document.addEventListener("DOMContentLoaded", function () {
    const tabLinks = document.querySelectorAll(".tab-link_ab");
    const tabContents = document.querySelectorAll(".tab-content_ab");

    tabLinks.forEach(link => {
        link.addEventListener("click", function (e) {
            e.preventDefault();

            // Remove "active" from all links and tab contents
            tabLinks.forEach(l => l.classList.remove("active"));
            tabContents.forEach(c => c.classList.remove("active"));

            // Activate clicked tab link
            this.classList.add("active");

            // Show corresponding content
            const targetId = this.getAttribute("href").substring(1);
            const targetContent = document.getElementById(targetId);
            if (targetContent) {
                targetContent.classList.add("active");
            }
        });
    });
});

document.addEventListener('DOMContentLoaded', () => {
    const cards = document.querySelectorAll('.ab_partner-card');

    const revealCards = () => {
        cards.forEach((card, index) => {
            const top = card.getBoundingClientRect().top;
            const windowHeight = window.innerHeight;
            if (top < windowHeight - 50) {
                setTimeout(() => {
                    card.style.opacity = '1';
                    card.style.transform = 'translateY(0)';
                }, index * 100); // staggered animation
            }
        });
    };

    window.addEventListener('scroll', revealCards);
    revealCards(); // trigger on load
});