// script to handle ctrl+k to open search modal

window.areteSearch = {
  start(ref) {
    this.stop();
    this.handler = (e) => {
      if (e.ctrlKey && e.key.toLowerCase() === "k") {
        e.preventDefault();
        ref.invokeMethodAsync("Toggle");
      }
    };
    document.addEventListener("keydown", this.handler);
  },
  stop() {
    document.removeEventListener("keydown", this.handler);
  },
};

window.areteDialog = {
  open(dialog, dotNetRef) {
    if (!dialog) return;

    if (!dialog._areteBound) {
      dialog._areteBound = true;

      dialog.addEventListener("close", () => {
        if (dialog._areteRef) {
          dialog._areteRef.invokeMethodAsync("OnNativeDialogClosed");
        }
      });

      if (!("closedBy" in HTMLDialogElement.prototype)) {
        const outside = (e) => {
          const r = dialog.getBoundingClientRect();
          return (
            e.clientX < r.left ||
            e.clientX > r.right ||
            e.clientY < r.top ||
            e.clientY > r.bottom
          );
        };
        let pressedOutside = false;
        dialog.addEventListener("pointerdown", (e) => {
          pressedOutside = outside(e);
        });
        dialog.addEventListener("pointerup", (e) => {
          if (pressedOutside && outside(e) && dialog.open) {
            dialog.close();
          }
        });
      }
    }

    dialog._areteRef = dotNetRef;
    if (!dialog.open) {
      dialog.showModal();
    }
  },
  close(dialog) {
    if (dialog && dialog.open) {
      dialog.close();
    }
  },
};

// js helper for theme change
window.areteTheme = {
    get() {
        try {
            return localStorage.getItem("color-scheme") || "system";
        } catch {
            return "system";
        }
    },
    set(mode) {
        const meta = document.querySelector('meta[name="color-scheme"]');
        const isExplicit = mode === "light" || mode === "dark";

        if (meta) {
            meta.content = isExplicit ? mode : "light dark";
        }

        try {
            if (isExplicit) {
                localStorage.setItem("color-scheme", mode);
            } else {
                localStorage.removeItem("color-scheme");
            }
        } catch { }
    },
};