const API_BASE = '/api/trainings';

async function loadTrainings() {
    const res = await fetch(API_BASE);
    const trainings = await res.json();
    const tbody = document.getElementById('trainingsBody');
    tbody.innerHTML = '';

    trainings.forEach(t => {
        const row = tbody.insertRow();
        row.insertCell(0).innerText = t.title;
        row.insertCell(1).innerText = t.authorName;
        row.insertCell(2).innerText = new Date(t.date).toLocaleString();

        // Статус с выпадающим списком
        const statusCell = row.insertCell(3);
        const select = document.createElement('select');
        select.className = 'status-select';
        ['Planned', 'InProgress', 'Completed', 'Cancelled'].forEach(s => {
            const opt = document.createElement('option');
            opt.value = s;
            opt.text = s;
            if (t.status === s) opt.selected = true;
            select.appendChild(opt);
        });
        select.onchange = () => changeStatus(t.id, select.value);
        statusCell.appendChild(select);

        row.insertCell(4).innerText = t.priority;

        const actionsCell = row.insertCell(5);
        actionsCell.className = 'action-buttons';

        const editBtn = document.createElement('button');
        editBtn.innerText = '✏️ Ред.';
        editBtn.onclick = () => editTraining(t);

        const deleteBtn = document.createElement('button');
        deleteBtn.innerText = '🗑️ Удалить';
        deleteBtn.onclick = () => deleteTraining(t.id);

        actionsCell.appendChild(editBtn);
        actionsCell.appendChild(deleteBtn);
    });
}

async function createTraining() {
    const training = {
        title: document.getElementById('title').value,
        authorName: document.getElementById('author').value,
        description: document.getElementById('description').value,
        date: document.getElementById('date').value || new Date().toISOString(),
        priority: document.getElementById('priority').value
    };
    if (!training.title) {
        alert("Введите название тренировки");
        return;
    }
    await fetch(API_BASE, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(training)
    });
    clearForm();
    loadTrainings();
}

function clearForm() {
    document.getElementById('title').value = '';
    document.getElementById('author').value = '';
    document.getElementById('description').value = '';
    document.getElementById('date').value = '';
    document.getElementById('priority').value = 'Normal';
}

async function editTraining(training) {
    const newTitle = prompt("Новое название:", training.title);
    if (!newTitle) return;
    const updated = { ...training, title: newTitle };
    await fetch(`${API_BASE}/${training.id}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(updated)
    });
    loadTrainings();
}

async function deleteTraining(id) {
    if (confirm("Удалить тренировку?")) {
        await fetch(`${API_BASE}/${id}`, { method: 'DELETE' });
        loadTrainings();
    }
}

async function changeStatus(id, newStatus) {
    await fetch(`${API_BASE}/${id}/status`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(newStatus)
    });
    loadTrainings();
}

document.getElementById('createBtn').addEventListener('click', createTraining);
loadTrainings();