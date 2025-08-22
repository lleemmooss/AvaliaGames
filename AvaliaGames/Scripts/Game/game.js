document.addEventListener("DOMContentLoaded", async function () {
    const token = localStorage.getItem("token");
    const userId = Number(localStorage.getItem("userId"));
    const role = localStorage.getItem("role");
    const isAdmin = role === "1" ;

    const gameModalEl = document.getElementById("gameModal");
    const gameModal = new bootstrap.Modal(gameModalEl);

    const reviewModalEl = document.getElementById("reviewModal");
    const reviewModal = reviewModalEl ? new bootstrap.Modal(reviewModalEl) : null;
    let currentReviewGameId = null;
    let currentReviewId = null;

    let games = [];
    let publishers = [];
    let currentPage = 1;
    const pageSize = 10;
    let filterName = "";

    // 🔒 Mostrar/ocultar botão "Adicionar Game" conforme role
    const btnAddGameEl = document.getElementById("btnAddGame");
    if (btnAddGameEl) {
        if (!isAdmin) {
            btnAddGameEl.classList.add("d-none");
        } else {
            btnAddGameEl.classList.remove("d-none");
        }
    }

    // Upload de imagem
    async function uploadImage(file) {
        const formData = new FormData();
        formData.append("file", file);

        const resp = await fetch("/api/upload/image", {
            method: "POST",
            headers: { "Authorization": `Bearer ${token}` },
            body: formData
        });

        if (!resp.ok) throw new Error("Erro ao enviar a imagem");
        const data = await resp.json();
        return data.Url;
    }

    // Carrega publishers
    async function loadPublishers() {
        try {
            const resp = await fetch("/api/publishers", { headers: { "Authorization": `Bearer ${token}` } });
            if (!resp.ok) throw new Error("Erro ao carregar publishers");
            publishers = await resp.json();
            const select = document.getElementById("publisher");
            select.innerHTML = '<option value="">Selecione um publisher</option>';
            publishers.forEach(p => {
                const option = document.createElement("option");
                option.value = p.Id;
                option.textContent = p.Name;
                select.appendChild(option);
            });
        } catch (err) {
            alert(err.message);
        }
    }

    // Carrega games (com ou sem filtro de busca por nome)
    async function loadGames() {
        const url = filterName
            ? `/api/games/search?name=${encodeURIComponent(filterName)}`
            : "/api/games";

        const resp = await fetch(url, { headers: { "Authorization": `Bearer ${token}` } });
        games = await resp.json();
        currentPage = 1;
        renderTable();
        renderPagination();
    }

    function renderTable() {
        const container = document.querySelector("#gamesContainer");
        container.innerHTML = "";

        const start = (currentPage - 1) * pageSize;
        const end = start + pageSize;
        const pageGames = games.slice(start, end);

        pageGames.forEach(u => {
            const adminButtons = isAdmin
                ? `
                    <button class="btn btn-sm btn-primary" onclick="editGames(${u.Id})">Editar</button>
                    <button class="btn btn-sm btn-danger" onclick="deleteGame(${u.Id})">Excluir</button>
                  `
                : "";

            container.innerHTML += `
            <div class="col-12">
                <div class="card shadow-sm p-3 d-flex flex-row">
                    <img src="${u.Photo}" alt="Capa do jogo" class="img-thumbnail me-3" style="width: 120px; height: auto;">
                    <div class="flex-grow-1">
                        <h5>${u.Title}</h5>
                        <p><strong>Publisher:</strong> ${u.Publisher.Name}</p>
                        <p><strong>Gênero:</strong> ${u.Genre}</p>
                        <p><strong>Lançamento:</strong> ${u.DateRelease}</p>
                        <p><strong>Descrição:</strong> ${u.Description}</p>
                        <div class="mt-2">
                            ${adminButtons}
                            <button class="btn btn-sm btn-warning" onclick="openReview(${u.Id})">Avalie!</button>
                        </div>
                    </div>
                </div>
            </div>
        `;
        });
    }

    function renderPagination() {
        const totalPages = Math.ceil(games.length / pageSize);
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

    // Inicialização
    await loadPublishers();
    await loadGames();

    // 🔹 Busca por nome (sem perder nada do resto)
    document.getElementById("btnSearchGame").addEventListener("click", function () {
        filterName = document.getElementById("searchGame").value.trim();
        loadGames();
    });

    // Botão adicionar game (só abre modal se for Admin)
    const btnAddGame = document.getElementById("btnAddGame");
    if (btnAddGame) {
        btnAddGame.addEventListener("click", function () {
            if (!isAdmin) return; // guarda extra de segurança no front
            document.getElementById("gamesForm").reset();
            document.getElementById("gameId").value = "";
            document.getElementById("title").readOnly = false;
            document.getElementById("publisher").disabled = false;
            document.getElementById("genre").disabled = false;
            document.getElementById("description").disabled = false;
            document.getElementById("dateRelease").disabled = false;
            document.getElementById("photo").disabled = false;
            gameModal.show();
        });
    }

    // Salvar game
    document.getElementById("gamesForm").addEventListener("submit", async function (e) {
        e.preventDefault();

        const id = document.getElementById("gameId").value;
        const data = {
            Id: id ? Number(id) : undefined,
            Title: document.getElementById("title").value,
            PublisherId: Number(document.getElementById("publisher").value),
            Genre: document.getElementById("genre").value,
            Description: document.getElementById("description").value,
            DateRelease: document.getElementById("dateRelease").value,
            Photo: document.getElementById("photo").files.length > 0
                ? await uploadImage(document.getElementById("photo").files[0])
                : document.getElementById("photo").value
        };

        const method = id ? "PUT" : "POST";
        const url = id ? `/api/games/${id}` : "/api/games";

        try {
            const resp = await fetch(url, {
                method,
                headers: { "Content-Type": "application/json", "Authorization": `Bearer ${token}` },
                body: JSON.stringify(data)
            });
            if (!resp.ok) throw new Error("Erro ao salvar game");
            gameModal.hide();
            loadGames();
        } catch (err) {
            alert(err.message);
        }
    });

    // Editar game
    window.editGames = async function (id) {
        try {
            await loadPublishers();
            const resp = await fetch(`/api/games/${id}`, { headers: { "Authorization": `Bearer ${token}` } });
            if (!resp.ok) throw new Error("Erro ao buscar game");
            const u = await resp.json();
            document.getElementById("gameId").value = u.Id;
            document.getElementById("title").value = u.Title;
            document.getElementById("publisher").value = u.PublisherId;
            document.getElementById("genre").value = u.Genre;
            document.getElementById("description").value = u.Description;
            document.getElementById("dateRelease").value = u.DateRelease;
            document.getElementById("photo").disabled = false;
            gameModal.show();
        } catch (err) { alert(err.message); }
    };

    // Excluir game
    window.deleteGame = async function (id) {
        if (!confirm("Deseja realmente excluir este game?")) return;
        try {
            const resp = await fetch(`/api/games/${id}`, { method: "DELETE", headers: { "Authorization": `Bearer ${token}` } });
            if (!resp.ok) throw new Error("Erro ao excluir game");
            loadGames();
        } catch (err) { alert(err.message); }
    };

    // Abrir modal de avaliação
    window.openReview = async function (gameId) {
        currentReviewGameId = gameId;
        currentReviewId = null;

        document.getElementById("reviewComment").value = "";
        document.getElementById("reviewScore").value = "1";

        try {
            const resp = await fetch("/api/review", { headers: { "Authorization": `Bearer ${token}` } });
            if (resp.ok) {
                const reviews = await resp.json();
                const myReview = reviews.find(r => r.GameId === gameId && r.UserId === userId);
                if (myReview) {
                    currentReviewId = myReview.Id;
                    document.getElementById("reviewComment").value = myReview.Comment;
                    document.getElementById("reviewScore").value = myReview.Score;
                }
            }
        } catch (err) {
            console.log("Não foi possível carregar review existente:", err);
        }

        if (reviewModal) reviewModal.show();
    };

    // Salvar avaliação
    if (reviewModalEl) {
        const reviewForm = document.getElementById("reviewForm");
        reviewForm.addEventListener("submit", async function (e) {
            e.preventDefault();

            const comment = (document.getElementById("reviewComment")?.value || "").trim();
            const score = Number(document.getElementById("reviewScore").value);

            const payload = {
                UserId: userId,
                GameId: currentReviewGameId,
                Comment: comment,
                Score: score
            };

            try {
                let resp;
                if (currentReviewId) {
                    payload.Id = currentReviewId;
                    resp = await fetch(`/api/review/${currentReviewId}`, {
                        method: "PUT",
                        headers: {
                            "Content-Type": "application/json",
                            "Authorization": `Bearer ${token}`
                        },
                        body: JSON.stringify(payload)
                    });
                } else {
                    resp = await fetch("/api/review", {
                        method: "POST",
                        headers: {
                            "Content-Type": "application/json",
                            "Authorization": `Bearer ${token}`
                        },
                        body: JSON.stringify(payload)
                    });
                }

                if (!resp.ok) throw new Error("Erro ao salvar avaliação");

                reviewModal.hide();
                alert("Avaliação salva com sucesso!");
            } catch (err) {
                alert(err.message);
            }
        });
    }
});
