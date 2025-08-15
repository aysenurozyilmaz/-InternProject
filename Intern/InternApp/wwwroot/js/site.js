document.addEventListener("DOMContentLoaded", function () {
    const applyButton = document.getElementById('apply-btn'); // HTML’deki ID
    if (!applyButton) return;

    applyButton.addEventListener('click', function (event) {
        event.preventDefault();

        const internData = {
            FirstName: document.getElementById('FirstName').value,
            LastName: document.getElementById('LastName').value,
            Email: document.getElementById('Email').value,
            Phone: document.getElementById('Phone').value,
            University: document.getElementById('University').value,
            Department: document.getElementById('Department').value,
            InternshipStart: new Date(document.getElementById('InternshipStart').value).toISOString(),
            InternshipEnd: new Date(document.getElementById('InternshipEnd').value).toISOString()
        };

        fetch('https://localhost:7086/api/Interns', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(internData),
        })
            .then(async response => {
                const data = await response.json(); // JSON olarak parse
                if (!response.ok) {
                    // Hata mesajýný JSON’dan al
                    throw new Error(data.error || data.message || 'unknown error');
                }
                return data;
            })
            .then(data => {
                console.log('Successful:', data);
                alert('Your application has been submitted successfully!');
            })
            .catch(error => {
                console.error('Hata:', error);
                alert('An error occurred while submitting the application: ' + error.message);
            });
    });
});
