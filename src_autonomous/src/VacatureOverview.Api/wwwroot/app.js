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

async function fetchJson(url, options) {
  const response = await fetch(url, options);
  if (!response.ok) {
    let message = `Er ging iets mis (${response.status}).`;
    try {
      const problem = await response.json();
      if (problem.errors) message = Object.values(problem.errors).flat().join(" ");
      else if (problem.title) message = problem.title;
    } catch { /* no JSON body */ }
    throw new Error(message);
  }
  return response.status === 204 ? null : response.json();
}

async function loadOverview() {
  overviewStatus.textContent = "Laden…";
  try {
    const companies = await fetchJson("/api/overview");
    overviewList.replaceChildren(...companies.map(renderCompany));
    overviewStatus.textContent = companies.length === 0 ? "Er zijn op dit moment geen actieve vacatures." : "";
  } catch (error) {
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

async function loadCompanies() {
  try {
    const companies = await fetchJson("/api/companies");
    const options = companies.map(c => {
      const option = element("option", c.name);
      option.value = String(c.id);
      return option;
    });
    companySelect.replaceChildren(companySelect.options[0], ...options);
  } catch (error) {
    formStatus.textContent = `Kon de bedrijven niet laden: ${error.message}`;
  }
}

form.addEventListener("submit", async event => {
  event.preventDefault();
  const title = titleInput.value.trim();
  if (!companySelect.value) {
    formStatus.textContent = "Kies een bedrijf.";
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
    formStatus.textContent = error.message;
  } finally {
    submitButton.disabled = false;
  }
});

loadOverview();
loadCompanies();
