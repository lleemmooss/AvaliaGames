document.addEventListener("DOMContentLoaded", function () {
    const loginForm = document.getElementById("loginForm");

    if (loginForm) {
        loginForm.addEventListener("submit", async function (e) {
            e.preventDefault();

            const username = document.getElementById("username").value;
            const password = document.getElementById("password").value;

            try {
                // Login
                const loginResponse = await fetch("/api/login", {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json"
                    },
                    body: JSON.stringify({ username, password })
                });

                if (!loginResponse.ok) {
                    throw new Error("Falha no login");
                }

                const loginData = await loginResponse.json();

                // Armazena token e role
                localStorage.setItem("token", loginData.Token);
                if (loginData.Role) {
                    localStorage.setItem("role", loginData.Role);
                    localStorage.setItem("username", loginData.Username);
                    localStorage.setItem("userId", loginData.UserId);
                }
                console.log(loginData);

                // 🔹 Alteração feita aqui: cookie agora com SameSite=Lax
                document.cookie = `.ASPXAUTH=${loginData.Token}; path=/; SameSite=Lax`;

                // Exemplo de função que usa o token para requisições autenticadas
                async function apiFetch(url) {
                    const token = localStorage.getItem("token");
                    const resp = await fetch(url, {
                        headers: {
                            "Authorization": `Bearer ${token}`
                        }
                    });
                    if (!resp.ok) {
                        throw new Error(`Erro ao acessar ${url}`);
                    }
                    return resp.json();
                }

                

                //alert("Login realizado com sucesso!");
                window.location.href = "/Home/Index";

            } catch (err) {
                alert("Usuário ou senha inválidos.");
                console.error(err);
            }
        });
    }

    // 🔹 Logout para Admin
    const logoutBtnAdmin = document.getElementById("logoutBtnAdmin");
    if (logoutBtnAdmin) {
        logoutBtnAdmin.addEventListener("click", function () {
            localStorage.removeItem("token");
            localStorage.removeItem("role");

            alert("Logout realizado com sucesso!");
            window.location.href = "/Home/Index";
        });
    }

    // 🔹 Logout para CommonUser
    const logoutBtnUser = document.getElementById("logoutBtnUser");
    if (logoutBtnUser) {
        logoutBtnUser.addEventListener("click", function () {
            localStorage.removeItem("token");
            localStorage.removeItem("role");

            alert("Logout realizado com sucesso!");
            window.location.href = "/Home/Index";
        });
    }
});

// Abrir modal de registro
const btnOpenRegisterModal = document.getElementById("btnOpenRegisterModal");
if (btnOpenRegisterModal) {
    btnOpenRegisterModal.addEventListener("click", function () {
        const modalEl = document.getElementById("registerModal");
        const registerModal = new bootstrap.Modal(modalEl);
        registerModal.show();
    });
}

// Submissão do registro
const registerForm = document.getElementById("registerForm");
if (registerForm) {
    registerForm.addEventListener("submit", async function (e) {
        e.preventDefault();

        const username = document.getElementById("registerUsername").value.trim();
        const password = document.getElementById("registerPassword").value.trim();
        const nome = document.getElementById("registerNome").value.trim();
        const email = document.getElementById("registerEmail").value.trim();
        const repeatPassword = document.getElementById("registerRepeatPassword").value.trim();

        if (password !== repeatPassword) {
            alert("A senha e a repetição não conferem.");
            return;
        }

        try {
            const response = await fetch("/api/login/register", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({
                    Username: username,
                    Password: password,
                    Name: nome,
                    Email: email
                    
                })
            });

            if (response.ok) {
                alert("Usuário registrado com sucesso!");
                const modal = bootstrap.Modal.getInstance(document.getElementById("registerModal"));
                modal.hide();
                window.location.href = "/";
            } else {
                const err = await response.text();
                alert("Erro ao registrar: " + err);
            }
        } catch (error) {
            console.error(error);
            alert("Falha na comunicação com o servidor.");
        }
    });
}


// Alterar senha
document.getElementById("changePasswordForm").addEventListener("submit", async function (e) {
    e.preventDefault();

    const username = document.getElementById("changeUsername").value.trim();
    const oldPassword = document.getElementById("oldPassword").value.trim();
    const newPassword = document.getElementById("newPassword").value.trim();
    const repeatNewPassword = document.getElementById("repeatNewPassword").value.trim();

    if (newPassword !== repeatNewPassword) {
        alert("A nova senha e a repetição não conferem.");
        return;
    }

    try {
        const response = await fetch("/api/login/change", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                username: username,
                password: oldPassword,
                newPassword: newPassword
            })
        });

        if (response.ok) {
            const data = await response.json();
            alert(data.message || "Senha alterada com sucesso!");

            // Fecha modal e redireciona para home
            const modal = bootstrap.Modal.getInstance(document.getElementById("changePasswordModal"));
            modal.hide();
            window.location.href = "/";
        } else if (response.status === 401) {
            alert("Usuário ou senha atual inválidos.");
        } else {
            const err = await response.text();
            alert("Erro: " + err);
        }
    } catch (error) {
        alert("Falha na comunicação com o servidor.");
        console.error(error);
    }
});

