let allOptions = [];

document.addEventListener('DOMContentLoaded', loadOptionsId());

//общая функция для загрузки данных из api
function loadOptionsId() {
    fetch('https://localhost:7291/api/OptionResults')
        .then(response => response.json())
        .then(data => {
            const container = document.getElementById('options');
            
            if (!data || data.length === 0) {
                container.innerHTML = '<p>Опционов по выбранным параметрам нет</p>';
                return;
            }
            
            allOptions = data;

            displayOptions(allOptions);
            
            initSearch();
            
            addOptionClickHandlers();
        })
        .catch(error => {
            console.error('Ошибка:', error);
            document.getElementById('options').innerHTML = 
                '<p>Произошла ошибка при загрузке данных</p>';
        });
}

//функция отображения опционов
function displayOptions(options) {
    const container = document.getElementById('options');
    
    if (!options || options.length === 0) {
        container.innerHTML = '<p>Опционов по выбранным параметрам нет</p>';
        return;
    }
    
    let html = '';
    options.forEach(str => {
        html += `
            <p class="option" 
               data-id="${str}" 
               data-isCall="true"
               data-search="${str.toLowerCase()},call">
               ${str} Call
            </p>`;
        html += `
            <p class="option" 
               data-id="${str}" 
               data-isCall="false"
               data-search="${str.toLowerCase()},put">
               ${str} Put
            </p>`;
    });
    
    container.innerHTML = html;
    
    addOptionClickHandlers();
}

//функция длянажатия на необходимый опцион
function addOptionClickHandlers() {
    const options = document.querySelectorAll('.option');
    
    options.forEach(option => {
        option.addEventListener('click', function() {
            const optionId = this.getAttribute('data-id');
            const isCall = this.getAttribute('data-isCall');
            window.location.href = `./option.html?id=${encodeURIComponent(optionId)}&isCall=${isCall}`;
        });
    });
}

//фильтрация опционов для поиска
function filterOptions(searchTerm) {
    const allOptionElements = document.querySelectorAll('.option');
    
    if (searchTerm === '') {
        allOptionElements.forEach(option => {
            option.style.display = 'block';
        });
        return;
    }
    
    let hasVisibleOptions = false;
    
    allOptionElements.forEach(option => {
        const searchData = option.getAttribute('data-search') || '';
        
        if (searchData.includes(searchTerm)) {
            option.style.display = 'block';
            hasVisibleOptions = true;
        } else {
            option.style.display = 'none';
        }
    });
    
    const container = document.getElementById('options');
    const noResultsMsg = document.getElementById('no-results-message');
    
    if (!hasVisibleOptions) {
        if (!noResultsMsg) {
            const message = document.createElement('p');
            message.id = 'no-results-message';
            message.textContent = 'Ничего не найдено';
            message.style.textAlign = 'center';
            message.style.padding = '20px';
            message.style.color = '#666';
            container.appendChild(message);
        }
    } else if (noResultsMsg) {
        noResultsMsg.remove();
    }
}

//функция поиска опциона по id
function initSearch() {
    const searchField = document.getElementById('search-field');
    
    if (searchField.dataset.searchInitialized) {
        return;
    }
    
    searchField.placeholder = 'Поиск опционов...';
    
    searchField.addEventListener('input', function(e) {
        const searchTerm = e.target.value.trim().toLowerCase();
        filterOptions(searchTerm);
    });
        
    searchField.dataset.searchInitialized = 'true';
}
