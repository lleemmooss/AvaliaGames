document.addEventListener("DOMContentLoaded", function () {
    const token = localStorage.getItem("token");

    const userModalEl = document.getElementById("userModal");
    const userModal = new bootstrap.Modal(userModalEl);

    let users = []; // armazenar todos os usuários
    let currentPage = 1;
    const pageSize = 10;
    let filterName = ""; // filtro por nome

    // Carrega usuários
    async function loadUsers() {
        const url = filterName ? `/api/users/search?name=${encodeURIComponent(filterName)}` : "/api/users";
        const resp = await fetch(url, {
            headers: { "Authorization": `Bearer ${token}` }
        });
        users = await resp.json();
        currentPage = 1; // resetar página ao filtrar
        renderTable();
        renderPagination();
    }

    function renderTable() {
        const tbody = document.querySelector("#usersTable tbody");
        tbody.innerHTML = "";

        const start = (currentPage - 1) * pageSize;
        const end = start + pageSize;
        const pageUsers = users.slice(start, end);

        pageUsers.forEach(u => {
            tbody.innerHTML += `
                <tr>
                    <td>${u.Id}</td>
                    <td>${u.Username}</td>
                    <td>${u.Name}</td>
                    <td>${u.Email}</td>
                    <td>${u.Role}</td>
                    <td>
                        <button class="btn btn-sm btn-primary" onclick="editUser(${u.Id})">Editar</button>
                        <button class="btn btn-sm btn-danger" onclick="deleteUser(${u.Id})">Excluir</button>
                    </td>
                </tr>
            `;
        });
    }

    function renderPagination() {
        const totalPages = Math.ceil(users.length / pageSize);
        const pagination = document.getElementById("pagination");
        if (!pagination) return;

        pagination.innerHTML = "";

        for (let i = 1; i <= totalPages; i++) {
            const btn = document.createElement("button");
            btn.textContent = i;
            btn.className = "btn btn-sm " + (i === currentPage ? "btn-primary" : "btn-secondary");
            btn.addEventListener("click", () => {
                currentPage = i;
                renderTable();
                renderPagination();
            });
            pagination.appendChild(btn);
        }
    }

    loadUsers();

    // 🔹 Busca por nome
    const btnSearchUser = document.getElementById("btnSearchUser");
    btnSearchUser.addEventListener("click", function () {
        const input = document.getElementById("searchName");
        filterName = input.value.trim();
        loadUsers();
    });

    // Abrir modal para adicionar usuário
    const btnAddUser = document.getElementById("btnAddUser");
    btnAddUser.addEventListener("click", function () {
        document.getElementById("userForm").reset();
        document.getElementById("userId").value = "";
        document.getElementById("passwordGroup").style.display = "block";
        document.getElementById("userId").readOnly = false;
        document.getElementById("username").readOnly = false;
        document.getElementById("role").disabled = false;
        userModal.show();
    });

    // Salvar usuário (POST ou PUT)
    document.getElementById("userForm").addEventListener("submit", async function (e) {
        e.preventDefault();

        const id = document.getElementById("userId").value;
        const username = document.getElementById("username").value;
        const password = document.getElementById("password").value;
        const name = document.getElementById("name").value;
        const email = document.getElementById("email").value;
        const role = parseInt(document.getElementById("role").value);

        const data = id
            ? { Id: Number(id), Name: name, Email: email } // Update
            : { Username: username, Password: password, Name: name, Email: email, Role: role }; // Create

        const method = id ? "PUT" : "POST";
        const url = id ? `/api/users/${id}` : "/api/users";

        try {
            const resp = await fetch(url, {
                method,
                headers: {
                    "Content-Type": "application/json",
                    "Authorization": `Bearer ${token}`
                },
                body: JSON.stringify(data)
            });

            if (!resp.ok) throw new Error("Erro ao salvar usuário");

            userModal.hide();
            loadUsers();

        } catch (err) {
            alert(err.message);
        }
    });

    // Editar usuário
    window.editUser = async function (id) {
        try {
            const resp = await fetch(`/api/users/${id}`, {
                headers: { "Authorization": `Bearer ${token}` }
            });

            if (!resp.ok) throw new Error("Erro ao buscar usuário");

            const u = await resp.json();

            document.getElementById("userId").value = u.Id;
            document.getElementById("username").value = u.Username;
            document.getElementById("passwordGroup").style.display = "none"; // senha não editável
            document.getElementById("name").value = u.Name;
            document.getElementById("email").value = u.Email;
            document.getElementById("role").value = u.Role;

            document.getElementById("userId").readOnly = true;
            document.getElementById("username").readOnly = true;
            document.getElementById("role").disabled = true;

            userModal.show();
        } catch (err) {
            alert(err.message);
        }
    };

    // Excluir usuário
    window.deleteUser = async function (id) {
        if (!confirm("Deseja realmente excluir este usuário?")) return;

        try {
            const resp = await fetch(`/api/users/${id}`, {
                method: "DELETE",
                headers: { "Authorization": `Bearer ${token}` }
            });

            if (!resp.ok) throw new Error("Erro ao excluir usuário");

            loadUsers();
        } catch (err) {
            alert(err.message);
        }
    };
});
