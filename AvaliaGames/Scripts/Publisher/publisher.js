document.addEventListener("DOMContentLoaded", function () {
    const token = localStorage.getItem("token");

    const publisherModalEl = document.getElementById("publisherModal");
    const publisherModal = new bootstrap.Modal(publisherModalEl);

    let publishers = []; // armazenar todos os publishers
    let currentPage = 1;
    const pageSize = 10;
    let filterName = ""; // filtro por nome

    // Carrega publishers
    async function loadPublishers() {
        const url = filterName ? `/api/publishers/search?name=${encodeURIComponent(filterName)}` : "/api/publishers";
        const resp = await fetch(url, {
            headers: { "Authorization": `Bearer ${token}` }
        });
        publishers = await resp.json();
        currentPage = 1; // resetar página ao filtrar
        renderTable();
        renderPagination();
    }

    function renderTable() {
        const tbody = document.querySelector("#publishersTable tbody");
        tbody.innerHTML = "";

        const start = (currentPage - 1) * pageSize;
        const end = start + pageSize;
        const pagePublishers = publishers.slice(start, end);

        pagePublishers.forEach(u => {
            tbody.innerHTML += `
                <tr>
                    <td>${u.Id}</td>
                    <td>${u.Name}</td>
                    <td>${u.Country}</td>
                    <td>${u.Url}</td>
                    <td>
                        <button class="btn btn-sm btn-primary" onclick="editPublisher(${u.Id})">Editar</button>
                        <button class="btn btn-sm btn-danger" onclick="deletePublisher(${u.Id})">Excluir</button>
                    </td>
                </tr>
            `;
        });
    }

    function renderPagination() {
        const totalPages = Math.ceil(publishers.length / pageSize);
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

    loadPublishers();

    // 🔹 Busca por nome
    const btnSearchPublisher = document.getElementById("btnSearchPublisher");
    btnSearchPublisher.addEventListener("click", function () {
        const input = document.getElementById("searchPublisher");
        filterName = input.value.trim();
        loadPublishers();
    });

    // Abrir modal para adicionar publisher
    const btnAddPublisher = document.getElementById("btnAddPublisher");
    btnAddPublisher.addEventListener("click", function () {
        document.getElementById("publisherForm").reset();
        document.getElementById("publisherId").value = "";
        document.getElementById("name").readOnly = false;
        document.getElementById("country").readOnly = false;
        document.getElementById("url").disabled = false;
        publisherModal.show();
    });

    // Salvar usuário (POST ou PUT)
    document.getElementById("publisherForm").addEventListener("submit", async function (e) {
        e.preventDefault();

        const id = document.getElementById("publisherId").value;
        const name = document.getElementById("name").value;
        const country = document.getElementById("country").value;
        const site = document.getElementById("url").value;
        

        const data = id
            ? { Id: Number(id), Name: name, Country: country, Url: site } // Update
            : { Name: name, Country: country, Url: site }; // Create

        const method = id ? "PUT" : "POST";
        const url = id ? `/api/publishers/${id}` : "/api/publishers";

        try {
            const resp = await fetch(url, {
                method,
                headers: {
                    "Content-Type": "application/json",
                    "Authorization": `Bearer ${token}`
                },
                body: JSON.stringify(data)
            });

            if (!resp.ok) throw new Error("Erro ao salvar publisher");

            publisherModal.hide();
            loadPublishers();

        } catch (err) {
            alert(err.message);
        }
    });

    // Editar publisher
    window.editPublisher = async function (id) {
        try {
            const resp = await fetch(`/api/publishers/${id}`, {
                headers: { "Authorization": `Bearer ${token}` }
            });

            if (!resp.ok) throw new Error("Erro ao buscar publisher");

            const u = await resp.json();

            document.getElementById("publisherId").value = u.Id;
            document.getElementById("name").value = u.Name;
            document.getElementById("country").value = u.Country;
            document.getElementById("url").value = u.Url;
            
            
            publisherModal.show();
        } catch (err) {
            alert(err.message);
        }
    };

    // Excluir usuário
    window.deletePublisher = async function (id) {
        if (!confirm("Deseja realmente excluir este publisher?")) return;

        try {
            const resp = await fetch(`/api/publishers/${id}`, {
                method: "DELETE",
                headers: { "Authorization": `Bearer ${token}` }
            });

            if (!resp.ok) throw new Error("Erro ao excluir publisher");

            loadPublishers();
        } catch (err) {
            alert(err.message);
        }
    };
});
