// Melhoria progressiva: leva o foco ao primeiro campo inválido após a
// reexibição de um formulário pelo servidor. O fluxo continua funcionando
// normalmente sem JavaScript.
document.addEventListener("DOMContentLoaded", function () {
    var primeiroErro = document.querySelector(".input-validation-error");

    if (primeiroErro) {
        primeiroErro.focus();
    }
});

// Revela as ações do card selecionado em dispositivos de toque. No desktop,
// o hover e o foco por teclado já resolvem a revelação via CSS.
document.addEventListener("click", function (event) {
    var cards = document.querySelectorAll(".nota-card--selecionado");
    var dispositivoDeToque = window.matchMedia("(hover: none)").matches;
    var card = event.target.closest(".nota-card");

    if (!card || !dispositivoDeToque) {
        cards.forEach(function (selecionado) {
            selecionado.classList.remove("nota-card--selecionado");
        });

        return;
    }

    if (event.target.closest("a, button")) {
        return;
    }

    var jaSelecionado = card.classList.contains("nota-card--selecionado");

    cards.forEach(function (selecionado) {
        selecionado.classList.remove("nota-card--selecionado");
    });

    if (!jaSelecionado) {
        card.classList.add("nota-card--selecionado");
    }
});

document.addEventListener("keydown", function (event) {
    if (event.key !== "Escape") {
        return;
    }

    document.querySelectorAll(".nota-card--selecionado").forEach(function (card) {
        card.classList.remove("nota-card--selecionado");
    });
});
