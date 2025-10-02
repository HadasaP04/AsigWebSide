document.addEventListener('DOMContentLoaded', () => {
    const tooltipTriggerList = document.querySelectorAll('[data-bs-toggle="tooltip"]');
    const tooltipList = [...tooltipTriggerList].map(tooltipTriggerEl => new bootstrap.Tooltip(tooltipTriggerEl));

    const timelineEvents = document.querySelectorAll('.timeline-event');

    timelineEvents.forEach(event => {
        const dot = event.querySelector('.timeline-dot');
        const content = event.querySelector('.timeline-content');

        event.addEventListener('mouseenter', () => {
            content.classList.add('border-primary'); 
        });

        event.addEventListener('mouseleave', () => {
            content.classList.remove('border-primary');
        });

        event.addEventListener('click', () => {
            timelineEvents.forEach(e => e.classList.remove('active-event'));

            event.classList.add('active-event');

            const title = event.querySelector('h5').textContent;
            console.log(`Evento de la línea de tiempo seleccionado: ${title}`);
        });
    });

    const btnFamilia = document.getElementById("btnFamilia");
    const familiaPanel = document.getElementById("familiaPanel");
    const closeFamilia = document.getElementById("closeFamilia");

    if (btnFamilia && familiaPanel && closeFamilia) {
        btnFamilia.addEventListener("click", () => {
            familiaPanel.classList.add("active");
        });

        closeFamilia.addEventListener("click", () => {
            familiaPanel.classList.remove("active");
        });
    }

    document.querySelectorAll('.timeline-toggle').forEach(title => {
        title.addEventListener('click', () => {
            const desc = title.nextElementSibling;
            desc.style.display = desc.style.display === 'block' ? 'none' : 'block';
        });
    });

    document.querySelectorAll('.family-toggle-btn').forEach(button => {
        button.addEventListener('click', (e) => {
            e.stopPropagation();

            const cardBody = button.closest('.card-body');
            const desc = cardBody.querySelector('.family-description');

            if (desc.style.display === 'block') {
                desc.style.display = 'none';
                button.textContent = 'Ver Más';
                button.classList.replace('btn-secondary', 'btn-outline-secondary');
            } else {
                desc.style.display = 'block';
                button.textContent = 'Ocultar';
                button.classList.replace('btn-outline-secondary', 'btn-secondary');
            }
        });
    });

    document.addEventListener('DOMContentLoaded', function () {
        const iframes = document.querySelectorAll('.youtube-trailer');

        iframes.forEach(iframe => {
            let fullUrl = iframe.getAttribute('src');

            if (fullUrl && fullUrl.includes('?')) {

                let cleanUrl = fullUrl.substring(0, fullUrl.indexOf('?'));

                iframe.setAttribute('src', cleanUrl);

                iframe.contentWindow.location.reload(true); 
            }
        });
    });

    document.addEventListener('DOMContentLoaded', function () {
        const iframes = document.querySelectorAll('.youtube-trailer');

        iframes.forEach(iframe => {
            let fullUrl = iframe.getAttribute('data-src'); 

            if (fullUrl) {
                let cleanUrl = fullUrl.split('?')[0]; 
                iframe.setAttribute('src', cleanUrl); 
            }
        });
    });

    document.addEventListener('DOMContentLoaded', function () {
        const contactForm = document.getElementById('contactForm');

        if (contactForm) {
            contactForm.addEventListener('submit', function (event) {

                event.preventDefault();
                event.stopPropagation();

                const form = this;
                let isValid = true;

                form.querySelectorAll('.form-control').forEach(input => {
                    input.classList.remove('is-invalid');
                    input.classList.remove('is-valid');
                });

                const nameInput = document.getElementById('name');
                if (nameInput.value.trim() === '') {
                    nameInput.classList.add('is-invalid');
                    isValid = false;
                } else {
                    nameInput.classList.add('is-valid');
                }

                const emailInput = document.getElementById('email');
                const emailValue = emailInput.value.trim();
                const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

                if (emailValue === '' || !emailRegex.test(emailValue)) {
                    emailInput.classList.add('is-invalid');
                    isValid = false;
                } else {
                    emailInput.classList.add('is-valid');
                }

                const messageInput = document.getElementById('message');
                if (messageInput.value.trim() === '') {
                    messageInput.classList.add('is-invalid');
                    isValid = false;
                } else {
                    messageInput.classList.add('is-valid');
                }

                const successMessage = document.getElementById('successMessage');

                if (isValid) {
                    successMessage.style.display = 'block';
                    form.reset(); 
                    setTimeout(() => {
                        successMessage.style.display = 'none';
                        form.querySelectorAll('.form-control').forEach(input => {
                            input.classList.remove('is-valid');
                        });
                    }, 5000);
                } else {
                    successMessage.style.display = 'none';
                }
            });
        }
    });

}); 