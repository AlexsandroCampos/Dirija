// Input masks. The server validates everything again; this only stops typing what would be rejected.
//   data-mask="phone"  -> (11) 98765-4321, at most 11 digits
//   data-mask="cpf"    -> 529.982.247-25, 11 digits
//   data-mask="digits" -> digits only, up to the input's maxlength
(function () {
  "use strict";
  const formats = {
    phone(d) {
      d = d.slice(0, 11);
      if (d.length <= 2) return d.length ? "(" + d : "";
      const rest = d.slice(2), split = d.length === 11 ? 5 : 4;
      return "(" + d.slice(0, 2) + ") " + (rest.length > split ? rest.slice(0, split) + "-" + rest.slice(split) : rest);
    },
    cpf(d) {
      d = d.slice(0, 11);
      return d.replace(/^(\d{3})(\d)/, "$1.$2").replace(/^(\d{3})\.(\d{3})(\d)/, "$1.$2.$3").replace(/\.(\d{3})(\d{1,2})$/, ".$1-$2");
    },
    digits(d, el) { const max = parseInt(el.getAttribute("maxlength"), 10); return isNaN(max) ? d : d.slice(0, max); }
  };
  function apply(el) {
    const fn = formats[el.dataset.mask];
    if (fn) el.value = fn(el.value.replace(/\D/g, ""), el);
  }
  document.querySelectorAll("input[data-mask]").forEach(el => {
    apply(el);
    el.addEventListener("input", () => apply(el));
  });
})();
