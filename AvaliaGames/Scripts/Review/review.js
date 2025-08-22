document.addEventListener("DOMContentLoaded", async function () {
    const token = localStorage.getItem("token");
    const userId = Number(localStorage.getItem("userId"));

    const reviewModalEl = document.getElementById("reviewModal");
    const reviewModal = reviewModalEl ? new bootstrap.Modal(reviewModalEl) : null;

    let currentReviewId = null;
    let currentReviewGameId = null;

    let reviews = [];
    let currentPage = 1;
    const pageSize = 10;
    let filterName = "";
    let filterType = "all"; // 🔹 all | mine

    // 🔹 Carregar reviews (com ou sem filtro de busca)
    async function loadReviews() {
        const url = filterName
            ? `/api/review/search?name=${encodeURIComponent(filterName)}`
            : "/api/review";

        const resp = await fetch(url, { headers: { "Authorization": `Bearer ${token}` } });
        if (!resp.ok) {
            alert("Erro ao carregar reviews");
            return;
        }
        let data = await resp.json();

        // 🔹 Aplica filtro "Minhas Avaliações"
        if (filterType === "mine") {
            data = data.filter(r => r.UserId === userId);
        }

        reviews = data;
        currentPage = 1;
        renderReviews();
        renderPagination();
    }

    function renderReviews() {
        const container = document.getElementById("reviewContainer");
        container.innerHTML = "";

        const start = (currentPage - 1) * pageSize;
        const end = start + pageSize;
        const pageReviews = reviews.slice(start, end);

        pageReviews.forEach(u => {
            container.innerHTML += `
                <div class="col-12">
                    <div class="card shadow-sm p-3 d-flex flex-row">
                        <img src="${u.Game?.Photo || '/images/no-photo.png'}" 
                             alt="Capa do jogo" 
                             class="img-thumbnail me-3" 
                             style="width: 120px; height: auto;">
                        <div class="flex-grow-1">
                            <h5>${u.Game?.Title || "Jogo desconhecido"}</h5>
                            <p><strong>Comentário:</strong> ${u.Comment}</p>
                            <p><strong>Avaliação:</strong> ${u.Score}</p>
                            <div class="mt-2">
                                ${u.UserId === userId
                    ? `<button class="btn btn-sm btn-warning" onclick="editReview(${u.Id})">Editar avaliação</button>`
                    : ""}
                            </div>
                        </div>
                    </div>
                </div>
            `;
        });
    }

    function renderPagination() {
        const totalPages = Math.ceil(reviews.length / pageSize);
        const pagination = document.getElementById("pagination");
        pagination.innerHTML = "";

        for (let i = 1; i <= totalPages; i++) {
            const btn = document.createElement("button");
            btn.textContent = i;
            btn.className = "btn btn-sm " + (i === currentPage ? "btn-primary" : "btn-secondary");
            btn.addEventListener("click", () => {
                currentPage = i;
                renderReviews();
                renderPagination();
            });
            pagination.appendChild(btn);
        }
    }

    window.editReview = async function (id) {
        currentReviewId = id;

        try {
            const resp = await fetch(`/api/review/${id}`, {
                headers: { "Authorization": `Bearer ${token}` }
            });
            if (!resp.ok) throw new Error("Erro ao buscar review");

            const review = await resp.json();
            currentReviewGameId = review.GameId;

            document.getElementById("reviewComment").value = review.Comment;
            document.getElementById("reviewScore").value = review.Score;

            if (reviewModal) reviewModal.show();
        } catch (err) {
            alert(err.message);
        }
    };

    if (reviewModalEl) {
        const reviewForm = document.getElementById("reviewForm");
        reviewForm.addEventListener("submit", async function (e) {
            e.preventDefault();

            const comment = (document.getElementById("reviewComment")?.value || "").trim();
            const score = Number(document.getElementById("reviewScore").value);

            const payload = {
                Id: currentReviewId,
                UserId: userId,
                GameId: currentReviewGameId,
                Comment: comment,
                Score: score
            };

            try {
                const resp = await fetch(`/api/review/${currentReviewId}`, {
                    method: "PUT",
                    headers: {
                        "Content-Type": "application/json",
                        "Authorization": `Bearer ${token}`
                    },
                    body: JSON.stringify(payload)
                });

                if (!resp.ok) throw new Error("Erro ao atualizar avaliação");

                reviewModal.hide();
                await loadReviews();
                alert("Avaliação atualizada com sucesso!");
            } catch (err) {
                alert(err.message);
            }
        });
    }

    // 🔎 Busca por jogo
    document.getElementById("btnSearchReview").addEventListener("click", function () {
        filterName = document.getElementById("searchReview").value.trim();
        loadReviews();
    });

    // 🔹 Evento para mudar filtro de tipo (All/Mine)
    document.querySelectorAll("input[name='reviewFilter']").forEach(radio => {
        radio.addEventListener("change", function () {
            filterType = this.value;
            loadReviews();
        });
    });

    // 🚀 Carregar reviews ao iniciar
    await loadReviews();
});
