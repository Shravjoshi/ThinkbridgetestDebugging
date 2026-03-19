document.addEventListener('DOMContentLoaded', function() {

fetch('http://localhost:5175/api/invoice')
        .then(resp => resp.json())
        .then(data => {

            let html = '<ul>';

            data.items.forEach(item => {
                html += `<li>${item.name} - $${item.price}</li>`;
            });

            html += '</ul>';

            document.getElementById('invoice-container').innerHTML = html;

        })
        .catch(err => console.error("Failed to load invoice:", err));

});