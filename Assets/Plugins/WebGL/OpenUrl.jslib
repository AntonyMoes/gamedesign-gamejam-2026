mergeInto(LibraryManager.library, {
    OpenUrlOnPointerUp: function (urlPtr) {
        var url = UTF8ToString(urlPtr);
        var handler = function () {
            document.removeEventListener("pointerup", handler, true);
            window.open(url, "_blank", "noopener");
        };
        document.addEventListener("pointerup", handler, true);
    }
});
