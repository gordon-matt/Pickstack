(function (window, document) {
    "use strict";

    var configElement = document.getElementById("pickstack-file-provider");
    var config = configElement ? JSON.parse(configElement.textContent || "{}") : {};
    var commands = null;
    var finder = null;

    if (!window.Pickstack || !window.elFinder || !window.jQuery) {
        console.error("Pickstack elFinder requires jQuery, jQuery UI, and elFinder.");
        return;
    }

    window.Pickstack.files.use({
        mount: function (element, options) {
            options = options || {};
            var host = document.createElement("div");
            host.style.height = "100%";
            element.innerHTML = "";
            element.appendChild(host);

            var elfOptions = {
                baseUrl: config.baseUrl,
                url: config.connectorUrl,
                height: Math.max(element.clientHeight || 0, config.minimumHeight || 560),
                resizable: !!config.resizable,
                rememberLastDir: !!config.rememberLastDir,
                useBrowserHistory: !!config.useBrowserHistory,
                commands: getCommands(config.disabledCommands || []),
                uiOptions: {
                    toolbar: config.toolbar
                }
            };

            if (options.root) {
                elfOptions.customData = { root: options.root };
            }

            if (options.type === "image") {
                elfOptions.onlyMimes = ["image"];
            } else if (options.type === "media") {
                elfOptions.onlyMimes = ["video", "audio"];
            } else if (options.type === "folder") {
                elfOptions.onlyMimes = ["directory"];
            }

            if (options.type === "folder") {
                elfOptions.commandsOptions = {
                    getfile: { folders: true }
                };
            }

            if (options.select) {
                elfOptions.getFileCallback = function (file) {
                    window.Pickstack.files.notify({
                        url: file.url,
                        name: file.name,
                        mime: file.mime
                    });
                };
            }

            // A missing language file leaves elFinder in English.
            if (!config.lang) {
                openFinder(host, elfOptions);
                return;
            }

            loadLanguage(config.baseUrl, config.lang).then(function (loaded) {
                if (loaded) {
                    elfOptions.lang = config.lang;
                }

                openFinder(host, elfOptions);
            });
        },
        currentFolder: function () {
            if (!finder) {
                return "";
            }

            var cwd = finder.cwd();
            if (!cwd) {
                return "";
            }

            if (cwd.url) {
                return cwd.url;
            }

            return typeof finder.url === "function" ? finder.url(cwd.hash) || "" : "";
        }
    });

    function openFinder(host, elfOptions) {
        finder = window.jQuery(host).elfinder(elfOptions).elfinder("instance");
    }

    function loadLanguage(baseUrl, lang) {
        var root = baseUrl.charAt(baseUrl.length - 1) === "/" ? baseUrl : baseUrl + "/";
        return new Promise(function (resolve) {
            var script = document.createElement("script");
            script.src = root + "js/i18n/elfinder." + lang + ".js";
            script.onload = function () { resolve(true); };
            script.onerror = function () {
                script.remove();
                resolve(false);
            };
            document.head.appendChild(script);
        });
    }

    function getCommands(disabled) {
        if (commands) {
            return commands.slice();
        }

        var available = window.elFinder.prototype._options.commands.slice();
        disabled.forEach(function (command) {
            var index = available.indexOf(command);
            if (index >= 0) {
                available.splice(index, 1);
            }
        });

        commands = available;
        return commands.slice();
    }
})(window, document);
