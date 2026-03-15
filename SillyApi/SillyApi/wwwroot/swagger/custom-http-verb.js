(function () {
    var standardMethods = {
        GET: true,
        PUT: true,
        POST: true,
        DELETE: true,
        OPTIONS: true,
        HEAD: true,
        PATCH: true,
        TRACE: true,
    };

    function readCustomVerbMap(ui) {
        var map = {};
        try {
            var specState = ui.specSelectors.specJson();
            if (!specState || typeof specState.toJS !== 'function') {
                return map;
            }

            var spec = specState.toJS();
            if (!spec || !spec.paths) {
                return map;
            }

            Object.keys(spec.paths).forEach(function (path) {
                var methods = spec.paths[path] || {};
                Object.keys(methods).forEach(function (method) {
                    var operation = methods[method] || {};
                    var description = operation.description || '';
                    var verbMatch = /Runtime verb is\s+([A-Z]+)\./i.exec(description);
                    if (!verbMatch) {
                        return;
                    }

                    var pathMatch = /Runtime path is\s+([^\s]+)\./i.exec(description);

                    var verb = verbMatch[1].toUpperCase();
                    if (standardMethods[verb]) {
                        return;
                    }

                    map[path.toLowerCase()] = {
                        verb: verb,
                        runtimePath: formatPath(pathMatch ? pathMatch[1] : path),
                    };
                });
            });
        } catch (_e) {
            return {};
        }

        return map;
    }

    function toPath(url) {
        try {
            return new URL(url, window.location.origin).pathname.toLowerCase();
        } catch (_e) {
            return (url || '').toLowerCase();
        }
    }

    function formatPath(pathText) {
        if (!pathText) {
            return '';
        }

        var path = String(pathText).trim().split('?')[0];
        if (path.charAt(0) !== '/') {
            path = '/' + path;
        }

        return path;
    }

    function normalizePath(pathText) {
        return formatPath(pathText).toLowerCase();
    }

    function rewriteUrlPath(url, runtimePath) {
        try {
            var parsedUrl = new URL(url, window.location.origin);
            parsedUrl.pathname = runtimePath;
            return parsedUrl.toString();
        } catch (_e) {
            return url;
        }
    }

    function applyCustomVerbLabels(customVerbMap) {
        var blocks = document.querySelectorAll('.opblock');

        blocks.forEach(function (block) {
            var methodEl = block.querySelector('.opblock-summary-method');
            var pathEl = block.querySelector('.opblock-summary-path');

            if (!methodEl || !pathEl) {
                return;
            }

            var documentedPath = block.dataset.documentedPath || normalizePath(pathEl.textContent);
            var customVerb = customVerbMap[documentedPath];

            if (!customVerb) {
                return;
            }

            block.dataset.documentedPath = documentedPath;

            if (methodEl.textContent !== customVerb.verb) {
                methodEl.textContent = customVerb.verb;
            }

            if (normalizePath(pathEl.textContent) !== normalizePath(customVerb.runtimePath)) {
                pathEl.textContent = customVerb.runtimePath;
            }

            methodEl.classList.add('custom-verb-method');
            block.classList.add('opblock-custom-verb');
            block.classList.add('opblock-custom-verb-' + customVerb.verb.toLowerCase());
        });
    }

    function installInterceptor() {
        if (!window.ui || typeof window.ui.getConfigs !== 'function') {
            window.setTimeout(installInterceptor, 100);
            return;
        }

        var ui = window.ui;
        var configs = ui.getConfigs();
        var previousInterceptor = configs.requestInterceptor;
        var customVerbMap = readCustomVerbMap(ui);

        configs.requestInterceptor = function (request) {
            var req = request || {};

            if (typeof previousInterceptor === 'function') {
                var modified = previousInterceptor(req);
                req = modified || req;
            }

            var path = toPath(req.url);
            var customVerb = customVerbMap[path];

            if (customVerb && String(req.method || '').toUpperCase() === 'POST') {
                req.method = customVerb.verb;
                req.url = rewriteUrlPath(req.url, customVerb.runtimePath);
            }

            return req;
        };

        applyCustomVerbLabels(customVerbMap);

        var renderQueued = false;
        function queueApply() {
            if (renderQueued) {
                return;
            }

            renderQueued = true;
            window.requestAnimationFrame(function () {
                renderQueued = false;
                customVerbMap = readCustomVerbMap(ui);
                applyCustomVerbLabels(customVerbMap);
            });
        }

        var observer = new MutationObserver(function () {
            queueApply();
        });

        var root = document.querySelector('.swagger-ui') || document.body;
        observer.observe(root, {
            childList: true,
            subtree: true,
        });
    }

    if (document.readyState === 'complete') {
        installInterceptor();
    } else {
        window.addEventListener('load', installInterceptor);
    }
})();
