let priceChart = null;

function loadOptionData() {
    // Получение выбранного опциона
    const urlParams = new URLSearchParams(window.location.search);
    const optionId = urlParams.get('id');
    const isCall = urlParams.get('isCall');
    
    if (!optionId || isCall === null) {
        showNoOptionSelected();
        return;
    }
    
    // Запрос в api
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
            
            const latestData = getLatestOptionData(data);
            
            showDataBlocks();
            
            displayOptionData(optionId, isCall, latestData);
            
            createPriceChart(data);
        })
        .catch(error => {
            console.error('Ошибка при загрузке данных опциона:', error);
            showError('Ошибка загрузки данных: ' + error.message);
        });
}

//функция при отсутствии выбранного опциона
function showNoOptionSelected() {
    hideDataBlocks();
    
    const infBlock = document.getElementById('inf-block');
    const title = document.getElementById('title');
    title.textContent = 'Информация об опционе';
    
    infBlock.innerHTML = `
        <div id="no-data-message" class="empty-state">
            <h3 class="empty-state-title">Опцион не выбран</h3>
            <p class="empty-state-description">
                Пожалуйста, вернитесь на главную страницу и выберите опцион для просмотра детальной информации.
            </p>
        </div>
    `;
}

//функция при отсутствии информации об опционе
function showNoDataAvailable() {
    hideDataBlocks();
        const infBlock = document.getElementById('inf-block');
    const title = document.getElementById('title');
    title.textContent = 'Информация об опционе';
    
    infBlock.innerHTML = `
        <div id="no-data-message" class="empty-state">
            <h3 class="empty-state-title">Данные не найдены</h3>
            <p class="empty-state-description">
                По выбранному опциону нет доступных данных. Возможно, данные еще не были загружены.
            </p>
        </div>
    `;
}

//функция для скрытия информации при ошибке
function hideDataBlocks() {
    document.getElementById('chart-container').style.display = 'none';
    document.querySelector('.section-title').style.display = 'none';
    document.getElementById('greeks-container').style.display = 'none';
    document.getElementById('option-inf').style.display = 'none';
}

//функция для отображения скрытой информации
function showDataBlocks() {
    document.getElementById('chart-container').style.display = 'block';
    document.querySelector('.section-title').style.display = 'block';
    document.getElementById('greeks-container').style.display = 'grid';
    document.getElementById('option-inf').style.display = 'grid';
}

//получение последнихданных об опционе
function getLatestOptionData(dataArray) {
    return dataArray.sort((a, b) => 
        new Date(b.fixationDate) - new Date(a.fixationDate)
    )[0];
}

//отображение информации об опционе
function displayOptionData(optionId, isCall, optionData) {
    document.getElementById('option-id').textContent = optionId;
    document.getElementById('option-type').textContent = 
        isCall === 'true' ? 'CALL' : 'PUT';
    document.getElementById('expiration-date').textContent = 
        formatDate(new Date(optionData.fixationDate));
    
    document.getElementById('strike').textContent = 
        formatNumber(optionData.assetPrice);
    
    document.getElementById('asset-price').textContent = 
        formatNumber(optionData.assetPrice);
    document.getElementById('current-price').textContent = 
        formatNumber(optionData.optionPrice);
    
    document.getElementById('delta').textContent = formatNumber(optionData.delta);
    document.getElementById('gamma').textContent = formatNumber(optionData.gamma);
    document.getElementById('theta').textContent = formatNumber(optionData.theta);
    document.getElementById('vega').textContent = formatNumber(optionData.vega);
    document.getElementById('rho').textContent = formatNumber(optionData.rho);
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

//функция создания графика
function createPriceChart(data) {
    const sortedData = data.sort((a, b) => 
        new Date(a.fixationDate) - new Date(b.fixationDate)
    );
    
    const dates = sortedData.map(item => 
        formatChartDate(new Date(item.fixationDate))
    );
    
    const optionPrices = sortedData.map(item => item.optionPrice);
    const assetPrices = sortedData.map(item => item.assetPrice);
    
    const ctx = document.getElementById('priceChart').getContext('2d');
    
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
                        text: 'Дата'
                    },
                    ticks: {
                        maxTicksLimit: 10,
                        autoSkip: true
                    }
                },
                y: {
                    type: 'linear',
                    display: true,
                    position: 'left',
                    grid: {
                        drawOnChartArea: true,
                    },
                },
                y1: {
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


