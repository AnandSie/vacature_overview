"use strict";

const overviewList = document.getElementById("overview");
const overviewStatus = document.getElementById("overview-status");
const form = document.getElementById("create-vacancy");
const companySelect = document.getElementById("company");
const titleInput = document.getElementById("title");
const descriptionInput = document.getElementById("description");
const formStatus = document.getElementById("form-status");
const submitButton = form.querySelector("button[type=submit]");

function element(tag, text, className) {
  const el = document.createElement(tag);
  if (text !== undefined && text !== null) el.textContent = text;
  if (className) el.className = className;
  return el;
}

class ApiError extends Error {
  constructor(status, message) {
    super(message);
    this.status = status;
  }
}

// The API answers in English; the page speaks Dutch.
const fieldMessages = {
  title: "Titel is verplicht en mag maximaal 200 tekens hebben.",
  description: "Omschrijving mag maximaal 4000 tekens hebben.",
};

async function fetchJson(url, options) {
  let response;
  try {
    response = await fetch(url, options);
  } catch {
    throw new ApiError(0, "Geen verbinding met de server.");
  }
  if (!response.ok) {
    let message = `Er ging iets mis (${response.status}). Probeer het later opnieuw.`;
    if (response.status === 400) {
      try {
        const problem = await response.json();
        const fields = Object.keys(problem.errors ?? {}).map(f => fieldMessages[f.toLowerCase()]).filter(Boolean);
        message = fields.length > 0 ? fields.join(" ") : "De invoer is ongeldig.";
      } catch {
        message = "De invoer is ongeldig.";
      }
    } else if (response.status === 404) {
      message = "Niet gevonden.";
    }
    throw new ApiError(response.status, message);
  }
  return response.status === 204 ? null : response.json();
}

let overviewRequest = 0;

async function loadOverview() {
  const request = ++overviewRequest;
  overviewStatus.textContent = "Laden…";
  try {
    const companies = await fetchJson("/api/overview");
    if (request !== overviewRequest) return; // a newer load is under way or done
    overviewList.replaceChildren(...companies.map(renderCompany));
    overviewStatus.textContent = companies.length === 0 ? "Er zijn op dit moment geen actieve vacatures." : "";
  } catch (error) {
    if (request !== overviewRequest) return;
    overviewStatus.textContent = `Kon het overzicht niet laden: ${error.message}`;
  }
}

function renderCompany(company) {
  const item = element("li", null, "company");
  item.append(element("h3", company.name), element("p", company.address, "address"));
  const vacancies = element("ul", null, "vacancies");
  for (const vacancy of company.vacancies) {
    const vacancyItem = element("li", null, "vacancy");
    vacancyItem.append(element("strong", vacancy.title));
    if (vacancy.description) vacancyItem.append(element("p", vacancy.description));
    vacancies.append(vacancyItem);
  }
  item.append(vacancies);
  return item;
}

// Loads run one after another, so an older response can never overwrite a newer one.
let companiesLoad = Promise.resolve();

function loadCompanies() {
  companiesLoad = companiesLoad.then(fetchCompanies);
  return companiesLoad;
}

async function fetchCompanies() {
  try {
    const companies = await fetchJson("/api/companies");
    const selected = companySelect.value;
    const options = companies.map(c => {
      const option = element("option", c.name);
      option.value = String(c.id);
      return option;
    });
    companySelect.replaceChildren(companySelect.options[0], ...options);
    if (companies.some(c => String(c.id) === selected)) companySelect.value = selected;
    return true;
  } catch (error) {
    formStatus.textContent = `Kon de bedrijven niet laden: ${error.message}`;
    return false;
  }
}

form.addEventListener("submit", async event => {
  event.preventDefault();
  const title = titleInput.value.trim();
  if (!companySelect.value) {
    // The list may be empty because loading failed: try again before asking.
    const loaded = companySelect.options.length > 1 || await loadCompanies();
    if (loaded) {
      formStatus.textContent = companySelect.options.length > 1 ? "Kies een bedrijf." : "Er zijn nog geen bedrijven.";
    }
    companySelect.focus();
    return;
  }
  if (!title) {
    formStatus.textContent = "Titel is verplicht.";
    titleInput.focus();
    return;
  }

  submitButton.disabled = true;
  formStatus.textContent = "Opslaan…";
  try {
    await fetchJson(`/api/companies/${encodeURIComponent(companySelect.value)}/vacancies`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ title, description: descriptionInput.value.trim() || null }),
    });
    titleInput.value = "";
    descriptionInput.value = "";
    formStatus.textContent = "Vacature opgeslagen.";
    await loadOverview();
  } catch (error) {
    if (error instanceof ApiError && error.status === 404) {
      // The company was deleted after the page loaded.
      const deleted = "Dit bedrijf bestaat niet meer.";
      const [loaded] = await Promise.all([loadCompanies(), loadOverview()]);
      formStatus.textContent = loaded
        ? `${deleted} Kies een ander bedrijf.`
        : `${deleted} ${formStatus.textContent}`; // keep the load error that loadCompanies wrote
    } else {
      formStatus.textContent = error.message;
    }
  } finally {
    submitButton.disabled = false;
  }
});

loadOverview();
loadCompanies();
