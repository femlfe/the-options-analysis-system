let priceChart = null;
let fullHistoricalData = [];
let activeGreekCharts = {};

// Функция для отображения ошибок
function showError(message) {
    console.error('Показать ошибку:', message);
    
    let errorContainer = document.getElementById('error-container');
    if (!errorContainer) {
        errorContainer = document.createElement('div');
        errorContainer.id = 'error-container';
        errorContainer.style.cssText = `
            position: fixed;
            top: 20px;
            right: 20px;
            z-index: 1000;
            max-width: 400px;
        `;
        document.body.appendChild(errorContainer);
    }
    
    const errorMessage = document.createElement('div');
    errorMessage.style.cssText = `
        background-color: #fee;
        border: 1px solid #f99;
        border-radius: 4px;
        padding: 12px 16px;
        margin-bottom: 10px;
        color: #c00;
        font-family: Arial, sans-serif;
        font-size: 14px;
        box-shadow: 0 2px 5px rgba(0,0,0,0.1);
    `;
    errorMessage.innerHTML = `<strong>Ошибка:</strong> ${message}`;
    errorContainer.appendChild(errorMessage);
    setTimeout(() => errorMessage.remove(), 5000);
}

function loadOptionData() {
    const urlParams = new URLSearchParams(window.location.search);
    const optionId = urlParams.get('id');
    const isCall = urlParams.get('isCall');
    
    if (!optionId || isCall === null) {
        showNoOptionSelected();
        return;
    }
    
    const apiUrl = `https://localhost:7291/api/OptionResults/${optionId}?type=${isCall}`;
    
    fetch(apiUrl)
        .then(response => {
            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }
            return response.json();
        })
        .then(data => {
            if (!data || data.length === 0) {
                showNoDataAvailable();
                return;
            }
            
            fullHistoricalData = data;
            const latestData = getLatestOptionData(data);
            showDataBlocks();
            displayOptionData(optionId, isCall, latestData);
            createPriceChart(data);
            attachGreekClickHandlers();
        })
        .catch(error => {
            console.error('Ошибка при загрузке данных опциона:', error);
            showError('Ошибка загрузки данных: ' + error.message);
        });
}

function showNoOptionSelected() {
    hideDataBlocks();
    const infBlock = document.getElementById('inf-block');
    const title = document.getElementById('title');
    if (title) {
        title.textContent = 'Информация об опционе';
    }
    if (infBlock) {
        infBlock.innerHTML = `
            <div id="no-data-message" class="empty-state">
                <h3 class="empty-state-title">Опцион не выбран</h3>
                <p class="empty-state-description">
                    Пожалуйста, вернитесь на главную страницу и выберите опцион для просмотра детальной информации.
                </p>
            </div>
        `;
    }
}

function showNoDataAvailable() {
    hideDataBlocks();
    const infBlock = document.getElementById('inf-block');
    const title = document.getElementById('title');
    
    if (title) {
        title.textContent = 'Информация об опционе';
    }
    
    if (infBlock) {
        infBlock.innerHTML = `
            <div id="no-data-message" class="empty-state">
                <h3 class="empty-state-title">Данные не найдены</h3>
                <p class="empty-state-description">
                    По выбранному опциону нет доступных данных. Возможно, данные еще не были загружены.
                </p>
            </div>
        `;
    }
}

function hideDataBlocks() {
    const chartContainer = document.getElementById('chart-container');
    const sectionTitle = document.querySelector('.section-title');
    const greeksContainer = document.getElementById('greeks-container');
    const optionInf = document.getElementById('option-inf');
    
    if (chartContainer) chartContainer.style.display = 'none';
    if (sectionTitle) sectionTitle.style.display = 'none';
    if (greeksContainer) greeksContainer.style.display = 'none';
    if (optionInf) optionInf.style.display = 'none';
}

function showDataBlocks() {
    const chartContainer = document.getElementById('chart-container');
    const sectionTitle = document.querySelector('.section-title');
    const greeksContainer = document.getElementById('greeks-container');
    const optionInf = document.getElementById('option-inf');
    
    if (chartContainer) chartContainer.style.display = 'block';
    if (sectionTitle) sectionTitle.style.display = 'block';
    if (greeksContainer) greeksContainer.style.display = 'grid';
    if (optionInf) optionInf.style.display = 'grid';
}

function getLatestOptionData(dataArray) {
    return dataArray.sort((a, b) => 
        new Date(b.fixationDate) - new Date(a.fixationDate)
    )[0];
}

function displayOptionData(optionId, isCall, optionData) {
    const elements = {
        'option-id': document.getElementById('option-id'),
        'option-type': document.getElementById('option-type'),
        'expiration-date': document.getElementById('expiration-date'),
        'asset-price': document.getElementById('asset-price'),
        'current-price': document.getElementById('current-price'),
        'delta': document.getElementById('delta'),
        'gamma': document.getElementById('gamma'),
        'theta': document.getElementById('theta'),
        'vega': document.getElementById('vega'),
        'rho': document.getElementById('rho')
    };
    
    if (elements['option-id']) elements['option-id'].textContent = optionId;
    if (elements['option-type']) elements['option-type'].textContent = isCall === 'true' ? 'CALL' : 'PUT';
    if (elements['expiration-date']) elements['expiration-date'].textContent = formatDate(new Date(optionData.fixationDate));
    if (elements['asset-price']) elements['asset-price'].textContent = formatNumber(optionData.assetPrice);
    if (elements['current-price']) elements['current-price'].textContent = formatNumber(optionData.optionPrice);
    if (elements['delta']) elements['delta'].textContent = formatNumber(optionData.delta);
    if (elements['gamma']) elements['gamma'].textContent = formatNumber(optionData.gamma);
    if (elements['theta']) elements['theta'].textContent = formatNumber(optionData.theta);
    if (elements['vega']) elements['vega'].textContent = formatNumber(optionData.vega);
    if (elements['rho']) elements['rho'].textContent = formatNumber(optionData.rho);
}

function formatDate(date) {
    const day = String(date.getDate()).padStart(2, '0');
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const year = date.getFullYear();
    const hours = String(date.getHours()).padStart(2, '0');
    const minutes = String(date.getMinutes()).padStart(2, '0');
    return `${day}.${month}.${year} ${hours}:${minutes}`;
}

function formatNumber(num) {
    if (num === null || num === undefined) return 'N/A';
    return Number(num).toFixed(6);
}

function createPriceChart(data) {
    const sortedData = data.sort((a, b) => 
        new Date(a.fixationDate) - new Date(b.fixationDate)
    );
    
    const dates = sortedData.map(item => 
        formatChartDate(new Date(item.fixationDate))
    );
    
    const optionPrices = sortedData.map(item => item.optionPrice);
    const assetPrices = sortedData.map(item => item.assetPrice);
    
    const canvas = document.getElementById('priceChart');
    if (!canvas) {
        console.error('Canvas элемент не найден');
        return;
    }
    
    const ctx = canvas.getContext('2d');
    
    if (priceChart) {
        priceChart.destroy();
    }
    
    priceChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: dates,
            datasets: [
                {
                    label: 'Цена опциона',
                    data: optionPrices,
                    borderColor: 'rgb(75, 192, 192)',
                    backgroundColor: 'rgba(75, 192, 192, 0.1)',
                    borderWidth: 2,
                    tension: 0.1,
                    yAxisID: 'y'
                },
                {
                    label: 'Цена актива',
                    data: assetPrices,
                    borderColor: 'rgb(255, 99, 132)',
                    backgroundColor: 'rgba(255, 99, 132, 0.1)',
                    borderWidth: 2,
                    tension: 0.1,
                    yAxisID: 'y1'
                }
            ]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            interaction: {
                mode: 'index',
                intersect: false,
            },
            plugins: {
                title: {
                    display: true,
                    text: 'Динамика цен опциона и актива'
                },
                tooltip: {
                    mode: 'index',
                    intersect: false
                }
            },
            scales: {
                x: {
                    title: {
                        display: true,
                        text: 'Дата и время'
                    },
                    ticks: {
                        maxTicksLimit: 10,
                        autoSkip: true
                    }
                },
                y: {
                    title: {
                        display: true,
                        text: 'Цена опциона (руб.)'
                    },
                    type: 'linear',
                    display: true,
                    position: 'left',
                    grid: {
                        drawOnChartArea: true,
                    },
                },
                y1: {
                    title: {
                        display: true,
                        text: 'Цена актива (руб.)'
                    },
                    type: 'linear',
                    display: true,
                    position: 'right',
                    grid: {
                        drawOnChartArea: false,
                    },
                }
            }
        }
    });
}

function formatChartDate(date) {
    const day = String(date.getDate()).padStart(2, '0');
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const hours = String(date.getHours()).padStart(2, '0');
    const minutes = String(date.getMinutes()).padStart(2, '0');
    return `${day}.${month} ${hours}:${minutes}`;
}

// Функция для получения единиц измерения грека
function getGreekUnit(greekName) {
    switch(greekName) {
        case 'delta':
            return 'безразмерная';
        case 'gamma':
            return '1/руб.';
        case 'theta':
            return 'руб./день';
        case 'vega':
            return 'руб./1% волатильности';
        case 'rho':
            return 'руб./1% ставки';
        default:
            return '';
    }
}

// Функция для получения справочной информации о греке
function getGreekDescription(greekName) {
    switch(greekName) {
        case 'delta':
            return {
                title: 'Что такое Delta?',
                description: 'Delta показывает, на сколько изменится цена опциона при изменении цены базового актива на 1 рубль.',
                influence: 'Влияние: Положительная дельта для CALL (0 до 1), отрицательная для PUT (-1 до 0). Чем ближе к 1 или -1, тем сильнее опцион реагирует на движение актива.'
            };
        case 'gamma':
            return {
                title: 'Что такое Gamma?',
                description: 'Gamma показывает скорость изменения дельты при изменении цены базового актива на 1 рубль.',
                influence: 'Влияние: Высокая гамма означает, что дельта быстро меняется, что характерно для опционов в деньгах (ATM) и перед экспирацией.'
            };
        case 'theta':
            return {
                title: 'Что такое Theta?',
                description: 'Theta (временной распад) показывает, на сколько уменьшается цена опциона за один день.',
                influence: 'Влияние: Всегда отрицательна для покупателя опциона. Чем ближе к экспирации, тем быстрее падает временная стоимость.'
            };
        case 'vega':
            return {
                title: 'Что такое Vega?',
                description: 'Vega показывает, на сколько изменится цена опциона при изменении волатильности на 1 процентный пункт.',
                influence: 'Влияние: Всегда положительна. Высокая вега означает, что опцион чувствителен к изменениям рыночной волатильности.'
            };
        case 'rho':
            return {
                title: 'Что такое Rho?',
                description: 'Rho показывает, на сколько изменится цена опциона при изменении безрисковой процентной ставки на 1 процентный пункт.',
                influence: 'Влияние: Положительна для CALL, отрицательна для PUT. Наибольшее значение для долгосрочных опционов.'
            };
        default:
            return {
                title: 'Информация',
                description: 'Опционный грек',
                influence: 'Показывает чувствительность цены опциона к различным факторам.'
            };
    }
}

// Функция для построения графика грека
function buildGreekChart(greekName) {
    if (!fullHistoricalData || fullHistoricalData.length === 0) {
        showError('Нет исторических данных для построения графика');
        return;
    }
    
    // Проверяем, существует ли уже график для этого грека
    if (activeGreekCharts[greekName]) {
        // Если существует, прокручиваем к нему
        const existingContainer = document.getElementById(`greek-chart-${greekName}`);
        if (existingContainer) {
            existingContainer.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
        return;
    }
    
    // Сортируем данные по дате
    const sortedData = [...fullHistoricalData].sort((a, b) => 
        new Date(a.fixationDate) - new Date(b.fixationDate)
    );
    
    const dates = sortedData.map(item => formatChartDate(new Date(item.fixationDate)));
    
    let values = [];
    let greekLabel = '';
    let color = '';
    let yAxisTitle = '';
    const greekInfo = getGreekDescription(greekName);
    const unit = getGreekUnit(greekName);
    
    // Определяем данные для конкретного грека с правильными единицами измерения
    switch(greekName) {
        case 'delta':
            values = sortedData.map(item => item.delta);
            greekLabel = 'Delta (Δ)';
            color = 'rgb(54, 162, 235)';
            yAxisTitle = `Delta (Δ) - ${unit}`;
            break;
        case 'gamma':
            values = sortedData.map(item => item.gamma);
            greekLabel = 'Gamma (Γ)';
            color = 'rgb(255, 159, 64)';
            yAxisTitle = `Gamma (Γ) - ${unit}`;
            break;
        case 'theta':
            values = sortedData.map(item => item.theta);
            greekLabel = 'Theta (Θ)';
            color = 'rgb(153, 102, 255)';
            yAxisTitle = `Theta (Θ) - ${unit}`;
            break;
        case 'vega':
            values = sortedData.map(item => item.vega);
            greekLabel = 'Vega (ν)';
            color = 'rgb(255, 99, 132)';
            yAxisTitle = `Vega (ν) - ${unit}`;
            break;
        case 'rho':
            values = sortedData.map(item => item.rho);
            greekLabel = 'Rho (ρ)';
            color = 'rgb(75, 192, 192)';
            yAxisTitle = `Rho (ρ) - ${unit}`;
            break;
        default:
            return;
    }
    
    // Создаем контейнер для графика
    const greeksContainer = document.getElementById('greeks-container');
    
    const chartContainer = document.createElement('div');
    chartContainer.id = `greek-chart-${greekName}`;
    chartContainer.className = 'greek-chart-container';
    chartContainer.innerHTML = `
        <div class="greek-chart-header">
            <span class="greek-chart-title"> Динамика грека ${greekLabel}</span>
            <button class="close-greek-chart" onclick="closeGreekChart('${greekName}')">✕ Закрыть</button>
        </div>
        <div class="greek-info-section" style="padding: 12px 20px; background: #f9fafc; border-bottom: 1px solid #e0e7ef; margin: 0;">
            <div style="margin-bottom: 8px;">
                <strong style="color: #5D5C5C; font-size: 0.95rem;"> ${greekInfo.title}</strong>
            </div>
            <div style="color: #5D5C5C; font-size: 0.85rem; line-height: 1.4; margin-bottom: 8px;">
                ${greekInfo.description}
            </div>
            <div style="color: #A3B6D1; font-size: 0.85rem; line-height: 1.4; border-left: 3px solid #A3B6D1; padding-left: 12px;">
                <strong> Влияние:</strong> ${greekInfo.influence}
            </div>
        </div>
        <div class="greek-chart-canvas">
            <canvas id="greekChart-${greekName}"></canvas>
        </div>
    `;
    
    // Вставляем после контейнера греков
    greeksContainer.insertAdjacentElement('afterend', chartContainer);
    
    // Создаем график
    const canvas = document.getElementById(`greekChart-${greekName}`);
    const ctx = canvas.getContext('2d');
    
    const newChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: dates,
            datasets: [{
                label: greekLabel,
                data: values,
                borderColor: color,
                backgroundColor: color.replace('rgb', 'rgba').replace(')', ', 0.1)'),
                borderWidth: 2,
                fill: true,
                tension: 0.1,
                pointRadius: 3,
                pointHoverRadius: 6
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                title: {
                    display: true,
                    text: `Изменение ${greekLabel} во времени`,
                    font: {
                        size: 14,
                        weight: 'bold'
                    }
                },
                tooltip: {
                    callbacks: {
                        label: function(context) {
                            let value = context.raw;
                            return `${context.dataset.label}: ${value.toFixed(6)} ${unit}`;
                        }
                    }
                }
            },
            scales: {
                x: {
                    title: {
                        display: true,
                        text: 'Дата и время',
                        font: {
                            weight: 'bold',
                            size: 12
                        }
                    },
                    ticks: {
                        maxTicksLimit: 10,
                        autoSkip: true
                    }
                },
                y: {
                    title: {
                        display: true,
                        text: yAxisTitle,
                        font: {
                            weight: 'bold',
                            size: 12
                        }
                    },
                    ticks: {
                        callback: function(value) {
                            return value.toFixed(4);
                        }
                    }
                }
            }
        }
    });
    
    activeGreekCharts[greekName] = newChart;
}

// Функция закрытия графика грека
window.closeGreekChart = function(greekName) {
    const chartContainer = document.getElementById(`greek-chart-${greekName}`);
    if (chartContainer) {
        // Уничтожаем объект Chart
        if (activeGreekCharts[greekName]) {
            activeGreekCharts[greekName].destroy();
            delete activeGreekCharts[greekName];
        }
        chartContainer.remove();
    }
};

// Прикрепляем обработчики кликов к элементам греков
function attachGreekClickHandlers() {
    const greekItems = document.querySelectorAll('.greek-item');
    greekItems.forEach(item => {
        const greekName = item.getAttribute('data-greek');
        if (greekName) {
            // Удаляем старый обработчик, если есть, и добавляем новый
            const newItem = item.cloneNode(true);
            item.parentNode.replaceChild(newItem, item);
            
            newItem.addEventListener('click', function(e) {
                e.stopPropagation();
                buildGreekChart(greekName);
            });
        }
    });
    
    // Восстанавливаем ID для элементов греков после замены
    document.getElementById('delta')?.setAttribute('id', 'delta');
    document.getElementById('gamma')?.setAttribute('id', 'gamma');
    document.getElementById('theta')?.setAttribute('id', 'theta');
    document.getElementById('vega')?.setAttribute('id', 'vega');
    document.getElementById('rho')?.setAttribute('id', 'rho');
}

// Инициализация при загрузке страницы
document.addEventListener('DOMContentLoaded', function() {
    console.log('DOM загружен, начинаем загрузку данных опциона');
    loadOptionData();
});