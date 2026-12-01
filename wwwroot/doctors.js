document
  .getElementById("loadDoctorsBtn")
  .addEventListener("click", loadDoctors);

async function loadDoctors() {
  const specialization = document
    .getElementById("specializationInput")
    .value.trim();
  const wrapper = document.getElementById("doctorsTableWrapper");
  const tbody = document.getElementById("doctorsTbody");
  const loading = document.getElementById("loading");
  const errorMsg = document.getElementById("errorMsg");

  tbody.innerHTML = "";
  loading.style.display = "block";
  errorMsg.style.display = "none";
  wrapper.style.display = "none";

  const url = specialization
    ? `/api/doctors/search?specialization=${encodeURIComponent(specialization)}`
    : `/api/doctors`;

  try {
    const response = await fetch(url, {
      method: "GET",
      headers: { Accept: "application/json" },
    });

    if (!response.ok) throw new Error(`Ошибка сервера: ${response.status}`);

    const doctors = await response.json();

    if (doctors.length === 0) {
      tbody.innerHTML = `<tr><td colspan="4" style="text-align:center; padding: 40px; color: #6b7280;">По вашему запросу ничего не найдено</td></tr>`;
    } else {
      doctors.forEach((d) => {
        const row = document.createElement("tr");
        row.innerHTML = `
                    <td style="color: #6b7280;">#${d.id}</td>
                    <td><strong>${d.fullName}</strong></td>
                    <td><span style="background: #e0e7ff; color: #3730a3; padding: 6px 12px; border-radius: 100px; font-size: 14px; font-weight: 600;">${d.specialization}</span></td>
                    <td>каб. ${d.cabinet}</td>
                `;
        tbody.appendChild(row);
      });
    }

    wrapper.style.display = "block"; // Показываем обертку таблицы
  } catch (err) {
    errorMsg.textContent = `Ошибка загрузки: ${err.message}`;
    errorMsg.style.display = "block";
  } finally {
    loading.style.display = "none";
  }
}
