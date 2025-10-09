const form = document.getElementById('checkinForm');
const visitorList = document.getElementById('visitorList');
const apiUrl = 'http://localhost:5214/api/visitor'; 


form.addEventListener('submit', async (e) => {
  e.preventDefault();
  const name = e.target.name.value.trim();
  if (!name) return;

  try {
    const response = await fetch(apiUrl, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ name })
    });

    if (response.ok) {
      form.reset();
      loadVisitors(); 
    } else {
      alert('Fel vid registrering');
    }
  } catch (err) {
    console.error(err);
    alert('Kunde inte ansluta till backend');
  }
});


async function loadVisitors() {
  try {
    const response = await fetch(apiUrl);
    if (response.ok) {
      const visitors = await response.json();
      visitorList.innerHTML = '';
      visitors.forEach(v => {
        const li = document.createElement('li');
        const name = v.name || 'Okänt namn';
        const time = v.timestamp ? new Date(v.timestamp).toLocaleString('sv-SE') : '';
        li.textContent = `${name} - ${time}`;
        visitorList.appendChild(li);
      });
    }
  } catch (err) {
    console.error(err);
  }
}


loadVisitors();
