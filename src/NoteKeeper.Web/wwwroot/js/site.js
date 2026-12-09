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

// Alternância de tema. O tema inicial é aplicado no <head> para evitar flash;
// aqui conectamos o controle e mantemos ícone, rótulo e estado acessível
// sincronizados com o tema ativo.
document.addEventListener("DOMContentLoaded", function () {
    var botaoTema = document.getElementById("alternar-tema");

    if (!botaoTema || !window.notekeeperTema) {
        return;
    }

    function temaAtual() {
        return window.notekeeperTema.obter();
    }

    function atualizarControleTema() {
        var escuro = temaAtual() === "dark";
        var icone = botaoTema.querySelector(".bi");
        var rotulo = escuro ? "Ativar tema claro" : "Ativar tema escuro";

        botaoTema.setAttribute("aria-label", rotulo);
        botaoTema.setAttribute("title", rotulo);
        botaoTema.setAttribute("aria-pressed", escuro ? "true" : "false");

        if (icone) {
            icone.classList.toggle("bi-sun", escuro);
            icone.classList.toggle("bi-moon-stars", !escuro);
        }
    }

    botaoTema.addEventListener("click", function () {
        window.notekeeperTema.definir(
            temaAtual() === "dark" ? "light" : "dark");
        atualizarControleTema();
    });

    if (window.matchMedia) {
        var consultaTema = window.matchMedia("(prefers-color-scheme: dark)");
        var acompanharTemaDoSistema = function () {
            if (!window.notekeeperTema.temPreferenciaSalva()) {
                atualizarControleTema();
            }
        };

        if (consultaTema.addEventListener) {
            consultaTema.addEventListener("change", acompanharTemaDoSistema);
        } else if (consultaTema.addListener) {
            consultaTema.addListener(acompanharTemaDoSistema);
        }
    }

    atualizarControleTema();
    botaoTema.hidden = false;
});

// Sincroniza o estado acessível do acionador da barra lateral. O componente
// offcanvas do Bootstrap gerencia abertura, backdrop e Escape, mas não atualiza
// aria-expanded nem devolve o foco ao gatilho; isso é feito aqui.
document.addEventListener("DOMContentLoaded", function () {
    var menuLateral = document.getElementById("menu-lateral");
    var acionadorMenu = document.getElementById("alternar-menu");

    if (!menuLateral || !acionadorMenu) {
        return;
    }

    menuLateral.addEventListener("shown.bs.offcanvas", function () {
        acionadorMenu.setAttribute("aria-expanded", "true");
    });

    menuLateral.addEventListener("hidden.bs.offcanvas", function () {
        acionadorMenu.setAttribute("aria-expanded", "false");
        acionadorMenu.focus();
    });
});
