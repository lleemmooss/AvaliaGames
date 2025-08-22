(function () {
    // Cria um input para o token JWT
    var authContainer = document.createElement("div");
    authContainer.style.margin = "10px 0";

    var label = document.createElement("label");
    label.innerText = "JWT Token: ";
    authContainer.appendChild(label);

    var input = document.createElement("input");
    input.type = "text";
    input.id = "swagger-jwt";
    input.style.width = "300px";
    authContainer.appendChild(input);

    var btn = document.createElement("button");
    btn.innerText = "Authorize";
    btn.onclick = function () {
        var token = document.getElementById("swagger-jwt").value;
        if (token) {
            window.authorizations.add("JWT", new SwaggerClient.ApiKeyAuthorization("Authorization", "Bearer " + token, "header"));
            alert("Token aplicado!");
        }
    };
    authContainer.appendChild(btn);

    // Adiciona ao topo do Swagger UI
    var target = document.getElementsByClassName("swagger-ui-wrap")[0];
    if (target) {
        target.insertBefore(authContainer, target.firstChild);
    }
})();
