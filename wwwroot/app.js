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
