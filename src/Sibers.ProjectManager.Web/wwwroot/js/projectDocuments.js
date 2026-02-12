// HTML5 drag & drop uploader for project documents (no third-party dependencies).

(() => {
  function attachUploader(cfg) {
    const dropZone = document.getElementById(cfg.dropZoneId);
    const fileInput = document.getElementById(cfg.fileInputId);
    const listEl = document.getElementById(cfg.listId);
    const errorEl = document.getElementById(cfg.errorId);

    if (!dropZone || !fileInput || !listEl || !errorEl) return;

    function setError(message) {
      errorEl.textContent = message || "";
    }

    function renderDoc(doc) {
      const li = document.createElement("li");
      li.className = "list-group-item d-flex justify-content-between align-items-center";
      li.setAttribute("data-document-id", String(doc.id));

      const left = document.createElement("div");
      const nameDiv = document.createElement("div");
      nameDiv.textContent = doc.originalFileName;
      const dateSmall = document.createElement("small");
      dateSmall.className = "text-muted";
      try {
        dateSmall.textContent = new Date(doc.uploadedAtUtc).toISOString();
      } catch {
        dateSmall.textContent = "";
      }
      left.appendChild(nameDiv);
      left.appendChild(dateSmall);

      const delBtn = document.createElement("button");
      delBtn.type = "button";
      delBtn.className = "btn btn-sm btn-outline-danger doc-delete";
      delBtn.textContent = "Delete";

      li.appendChild(left);
      li.appendChild(delBtn);
      return li;
    }

    async function uploadFiles(files) {
      setError("");
      if (!files || files.length === 0) return;

      const formData = new FormData();
      for (const f of files) {
        formData.append("files", f, f.name);
      }

      const resp = await fetch(cfg.uploadUrl, {
        method: "POST",
        body: formData,
        headers: {
          "RequestVerificationToken": cfg.antiforgeryToken
        }
      });

      const data = await resp.json().catch(() => null);

      if (!resp.ok) {
        setError((data && data.error) ? data.error : `Upload failed (${resp.status}).`);
        return;
      }

      if (!data || !data.created) return;

      for (const doc of data.created) {
        listEl.prepend(renderDoc(doc));
      }
    }

    async function deleteDoc(documentId) {
      setError("");
      const url = cfg.deleteUrlTemplate.replace("{documentId}", String(documentId));

      const formData = new FormData();
      formData.append("projectId", String(cfg.projectId));
      formData.append("documentId", String(documentId));

      const resp = await fetch(url, {
        method: "POST",
        body: formData,
        headers: {
          "RequestVerificationToken": cfg.antiforgeryToken
        }
      });

      const data = await resp.json().catch(() => null);
      if (!resp.ok) {
        setError((data && data.error) ? data.error : `Delete failed (${resp.status}).`);
        return;
      }

      const item = listEl.querySelector(`[data-document-id="${documentId}"]`);
      if (item) item.remove();
    }

    dropZone.addEventListener("click", () => fileInput.click());

    fileInput.addEventListener("change", (e) => {
      const files = e.target.files ? Array.from(e.target.files) : [];
      uploadFiles(files);
      fileInput.value = "";
    });

    dropZone.addEventListener("dragover", (e) => {
      e.preventDefault();
      dropZone.classList.add("drop-zone--over");
    });

    dropZone.addEventListener("dragleave", () => {
      dropZone.classList.remove("drop-zone--over");
    });

    dropZone.addEventListener("drop", (e) => {
      e.preventDefault();
      dropZone.classList.remove("drop-zone--over");
      const files = e.dataTransfer && e.dataTransfer.files ? Array.from(e.dataTransfer.files) : [];
      uploadFiles(files);
    });

    listEl.addEventListener("click", (e) => {
      const btn = e.target.closest(".doc-delete");
      if (!btn) return;
      const li = btn.closest("[data-document-id]");
      if (!li) return;
      const id = parseInt(li.getAttribute("data-document-id"), 10);
      if (!Number.isNaN(id)) deleteDoc(id);
    });
  }

  window.projectDocuments = { attachUploader };
})();

