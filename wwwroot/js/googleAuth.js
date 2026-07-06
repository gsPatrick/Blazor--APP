// Integração com a biblioteca oficial "Google Identity Services" (GIS).
//
// A biblioteca é carregada em index.html via:
//   <script src="https://accounts.google.com/gsi/client" async defer></script>
//
// A função googleAuth.signIn(clientId) inicializa o GIS e abre o fluxo de seleção de conta,
// devolvendo (via Promise) o JWT "credential" para o C#.
window.googleAuth = (function () {
    let initializedClientId = null;
    let pendingResolve = null;
    let pendingReject = null;

    // Callback disparado pelo GIS quando o usuário escolhe a conta e o token é emitido.
    function handleCredentialResponse(response) {
        if (pendingResolve) {
            pendingResolve(response.credential);
            reset();
        }
    }

    function reset() {
        pendingResolve = null;
        pendingReject = null;
    }

    function ensureInitialized(clientId) {
        if (!window.google || !google.accounts || !google.accounts.id) {
            throw new Error("A biblioteca Google Identity Services ainda não foi carregada.");
        }

        if (initializedClientId !== clientId) {
            google.accounts.id.initialize({
                client_id: clientId,
                callback: handleCredentialResponse,
                auto_select: false,
                cancel_on_tap_outside: true
            });
            initializedClientId = clientId;
        }
    }

    return {
        signIn: function (clientId) {
            return new Promise(function (resolve, reject) {
                try {
                    ensureInitialized(clientId);
                } catch (e) {
                    reject(e.message);
                    return;
                }

                pendingResolve = resolve;
                pendingReject = reject;

                // Abre o popup / One Tap para seleção de conta.
                google.accounts.id.prompt(function (notification) {
                    // Se o One Tap não puder ser exibido (bloqueado, sem cookies, etc.),
                    // renderizamos um botão temporário do Google e disparamos o clique,
                    // garantindo a abertura do popup de seleção de conta.
                    if (notification.isNotDisplayed() || notification.isSkippedMoment()) {
                        renderFallbackButton(clientId);
                    }
                });
            });
        }
    };

    function renderFallbackButton(clientId) {
        let container = document.getElementById("google-fallback-btn");
        if (!container) {
            container = document.createElement("div");
            container.id = "google-fallback-btn";
            container.style.position = "fixed";
            container.style.opacity = "0";
            container.style.pointerEvents = "auto";
            container.style.zIndex = "-1";
            document.body.appendChild(container);
        }
        container.innerHTML = "";
        google.accounts.id.renderButton(container, { type: "standard", size: "large" });

        // Dispara o clique programaticamente para abrir o popup de seleção de conta.
        const btn = container.querySelector('div[role="button"]');
        if (btn) {
            btn.click();
        }
    }
})();
