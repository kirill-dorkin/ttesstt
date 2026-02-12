// Simple employee AJAX lookup for wizard steps (no third-party dependencies).
// Expected endpoint response shape: [{ id: number, fullName: string, email: string }]

(() => {
  function buildLabel(item) {
    const name = (item.fullName || "").trim();
    const email = (item.email || "").trim();
    if (!name && !email) return "";
    if (!email) return name;
    if (!name) return email;
    return `${name} (${email})`;
  }

  function clearSuggestions(listEl) {
    listEl.innerHTML = "";
    listEl.classList.remove("show");
  }

  function renderSuggestions(listEl, items, onSelect) {
    clearSuggestions(listEl);
    if (!items || items.length === 0) return;

    for (const item of items) {
      const btn = document.createElement("button");
      btn.type = "button";
      btn.className = "list-group-item list-group-item-action";
      btn.textContent = buildLabel(item);
      btn.addEventListener("click", () => onSelect(item));
      listEl.appendChild(btn);
    }

    listEl.classList.add("show");
  }

  function fetchEmployees(endpointUrl, term, limit, signal) {
    const url = new URL(endpointUrl, window.location.origin);
    url.searchParams.set("term", term);
    url.searchParams.set("limit", String(limit));

    return fetch(url.toString(), {
      method: "GET",
      headers: { "Accept": "application/json" },
      signal
    }).then(r => {
      if (!r.ok) throw new Error(`Search failed (${r.status})`);
      return r.json();
    });
  }

  function attachSingle(cfg) {
    const inputEl = document.getElementById(cfg.inputId);
    const suggestionsEl = document.getElementById(cfg.suggestionsId);
    const hiddenEl = document.getElementById(cfg.hiddenInputId);
    const selectedLabelEl = document.getElementById(cfg.selectedLabelId);

    if (!inputEl || !suggestionsEl || !hiddenEl || !selectedLabelEl) return;

    let abortController = null;
    let lastTerm = "";

    function selectItem(item) {
      hiddenEl.value = String(item.id);
      selectedLabelEl.textContent = buildLabel(item);
      inputEl.value = "";
      clearSuggestions(suggestionsEl);
    }

    inputEl.addEventListener("input", () => {
      const term = (inputEl.value || "").trim();
      if (term.length < 2) {
        clearSuggestions(suggestionsEl);
        lastTerm = term;
        return;
      }

      if (term === lastTerm) return;
      lastTerm = term;

      if (abortController) abortController.abort();
      abortController = new AbortController();

      fetchEmployees(cfg.endpointUrl, term, cfg.limit || 10, abortController.signal)
        .then(items => renderSuggestions(suggestionsEl, items, selectItem))
        .catch(err => {
          if (err.name === "AbortError") return;
          clearSuggestions(suggestionsEl);
        });
    });

    document.addEventListener("click", (e) => {
      if (suggestionsEl.contains(e.target) || inputEl.contains(e.target)) return;
      clearSuggestions(suggestionsEl);
    });
  }

  function attachMulti(cfg) {
    const inputEl = document.getElementById(cfg.inputId);
    const suggestionsEl = document.getElementById(cfg.suggestionsId);
    const selectedContainerEl = document.getElementById(cfg.selectedContainerId);

    if (!inputEl || !suggestionsEl || !selectedContainerEl) return;

    const hiddenInputName = cfg.hiddenInputName || "ExecutorEmployeeIds";

    function getSelectedIds() {
      const ids = new Set();
      for (const badge of selectedContainerEl.querySelectorAll("[data-employee-id]")) {
        const id = parseInt(badge.getAttribute("data-employee-id"), 10);
        if (!Number.isNaN(id)) ids.add(id);
      }
      return ids;
    }

    function removeExecutor(id) {
      for (const badge of selectedContainerEl.querySelectorAll(`[data-employee-id="${id}"]`)) {
        badge.remove();
      }

      for (const input of selectedContainerEl.querySelectorAll(`input[type="hidden"][name="${hiddenInputName}"][value="${id}"]`)) {
        input.remove();
      }
    }

    function addExecutor(item) {
      const id = item.id;
      if (!id) return;
      const selected = getSelectedIds();
      if (selected.has(id)) {
        inputEl.value = "";
        clearSuggestions(suggestionsEl);
        return;
      }

      const badge = document.createElement("span");
      badge.className = "badge text-bg-secondary executor-badge";
      badge.setAttribute("data-employee-id", String(id));
      badge.textContent = buildLabel(item);

      const removeBtn = document.createElement("button");
      removeBtn.type = "button";
      removeBtn.className = "btn btn-sm btn-link text-light p-0 ms-2 executor-remove";
      removeBtn.setAttribute("aria-label", "Remove");
      removeBtn.innerHTML = "&times;";
      removeBtn.addEventListener("click", () => removeExecutor(id));

      badge.appendChild(removeBtn);

      const hidden = document.createElement("input");
      hidden.type = "hidden";
      hidden.name = hiddenInputName;
      hidden.value = String(id);

      selectedContainerEl.appendChild(badge);
      selectedContainerEl.appendChild(hidden);

      inputEl.value = "";
      clearSuggestions(suggestionsEl);
    }

    // Hook up remove buttons rendered by server.
    selectedContainerEl.addEventListener("click", (e) => {
      const btn = e.target.closest(".executor-remove");
      if (!btn) return;
      const badge = btn.closest("[data-employee-id]");
      if (!badge) return;
      const id = parseInt(badge.getAttribute("data-employee-id"), 10);
      if (!Number.isNaN(id)) removeExecutor(id);
    });

    let abortController = null;
    let lastTerm = "";

    inputEl.addEventListener("input", () => {
      const term = (inputEl.value || "").trim();
      if (term.length < 2) {
        clearSuggestions(suggestionsEl);
        lastTerm = term;
        return;
      }

      if (term === lastTerm) return;
      lastTerm = term;

      if (abortController) abortController.abort();
      abortController = new AbortController();

      fetchEmployees(cfg.endpointUrl, term, cfg.limit || 10, abortController.signal)
        .then(items => renderSuggestions(suggestionsEl, items, addExecutor))
        .catch(err => {
          if (err.name === "AbortError") return;
          clearSuggestions(suggestionsEl);
        });
    });

    document.addEventListener("click", (e) => {
      if (suggestionsEl.contains(e.target) || inputEl.contains(e.target)) return;
      clearSuggestions(suggestionsEl);
    });
  }

  window.employeeLookup = { attachSingle, attachMulti };
})();

