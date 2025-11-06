const links = document.querySelectorAll('.nav-btn');
const currentPage = window.location.pathname.split('/').pop();

links.forEach(link => {
    if (link.getAttribute('href') === currentPage) {
        link.classList.add('active');
    }
});
document.getElementById('uploadBtn').addEventListener('click', async () => {
    const fileInput = document.getElementById('photoInput');
    if (!fileInput.files.length) {
        alert("Выберите фотографию!");
        return;
    }

    const file = fileInput.files[0];
    const formData = new FormData();
    formData.append("photo", file);

    try {
        const response = await fetch('/api/analyze', {
            method: 'POST',
            body: formData
        });

        if (!response.ok) throw new Error("Ошибка при отправке файла");

        const data = await response.json();

        // Очищаем предыдущие результаты
        const resultBlock = document.getElementById('result');
        const resultText = document.getElementById('resultText');
        const img = document.getElementById('resultImage');
        img.style.display = 'none';
        resultText.textContent = "";

        // Проверяем, что пришёл результат
        if (data && data.result) {
            const { issues, compliance } = data.result;

            let text = "";
            if (issues && issues.length > 0) {
                text += "⚠️ Найденные проблемы:\n";
                issues.forEach((issue, i) => {
                    text += `  ${i + 1}. ${issue}\n`;
                });
                text += "\n";
            }

            if (compliance) {
                text += `📋 Соответствие: ${compliance}\n`;
            }

            resultText.textContent = text.trim();
        } else {
            resultText.textContent = "Результат анализа пустой.";
        }
    } catch (err) {
        alert(err.message);
    }
});
