<template>
  <div class="p-4">
    <div class="flex justify-content-between align-items-center mb-4">
      <h2 :style="{ color: '#c94f7c' }">Produse</h2>
      <Button
        label="Adauga Produs"
        icon="pi pi-plus"
        class="text-white"
        :style="{ backgroundColor: '#c94f7c', borderColor: '#c94f7c' }"
        @click="openModal"
      />
    </div>

    <DataTable :value="produse" :filters="filters" filterDisplay="row" responsiveLayout="scroll">
      <!-- Coloana ID -->
      <Column
        field="Id"
        dataType="numeric"
        :filter="true"
        showFilterMenuIcon="false"
        sortable
        :sortFunction="sortByString"
      >
        <template #header>
          <div class="flex flex-column align-items-center gap-1">
            <span>ID</span>
            <div class="flex gap-1">
              <input type="radio" :name="'align-id'" value="left" v-model="alignariColoane.Id" />
              <input type="radio" :name="'align-id'" value="center" v-model="alignariColoane.Id" />
              <input type="radio" :name="'align-id'" value="right" v-model="alignariColoane.Id" />
            </div>
          </div>
        </template>
        <template #filter="slotProps">
          <div class="flex flex-column gap-2">
            <InputText
              v-model="filters.Id.value"
              type="number"
              placeholder="Filtru ID"
              class="w-full"
              @input="onFilterInput('Id', $event.target.value)"
            />
          </div>
        </template>
        <template #body="slotProps">
          <div :style="{ textAlign: alignariColoane.Id }">{{ slotProps.data.Id }}</div>
        </template>
      </Column>

      <!-- Coloana Denumire -->

      <Column
        field="Denumire"
        :filter="true"
        @filter-menu-toggle.prevent.stop="onFilterIconClick"
        sortable
        :sortFunction="sortByString"
      >
        <template #header>
          <div class="flex flex-column align-items-center gap-1">
            <span>Denumire</span>
            <div class="flex gap-1">
              <input
                type="radio"
                :name="'align-denumire'"
                value="left"
                v-model="alignariColoane.Denumire"
              />
              <input
                type="radio"
                :name="'align-denumire'"
                value="center"
                v-model="alignariColoane.Denumire"
              />
              <input
                type="radio"
                :name="'align-denumire'"
                value="right"
                v-model="alignariColoane.Denumire"
              />
            </div>
          </div>
        </template>
        <template #filter="slotProps">
          <div class="flex flex-column gap-2">
            <InputText
              v-model="filters.Denumire.value"
              placeholder="Filtru Denumire"
              class="w-full"
              @input="onFilterInput('Denumire', $event.target.value)"
            />
          </div>
        </template>
        <template #body="slotProps">
          <div :style="{ textAlign: alignariColoane.Denumire }">{{ slotProps.data.Denumire }}</div>
        </template>
      </Column>

      <!-- Coloana Stoc -->
      <Column
        field="Stoc"
        :filter="true"
        showFilterMenuIcon="false"
        sortable
        :sortFunction="sortByString"
      >
        <template #header>
          <div class="flex flex-column align-items-center gap-1">
            <span>Stoc</span>
            <div class="flex gap-1">
              <input
                type="radio"
                :name="'align-stoc'"
                value="left"
                v-model="alignariColoane.Stoc"
              />
              <input
                type="radio"
                :name="'align-stoc'"
                value="center"
                v-model="alignariColoane.Stoc"
              />
              <input
                type="radio"
                :name="'align-stoc'"
                value="right"
                v-model="alignariColoane.Stoc"
              />
            </div>
          </div>
        </template>
        <template #filter="slotProps">
          <div class="flex flex-column gap-2">
            <InputText
              v-model="filters.Stoc.value"
              placeholder="Filtru Stoc"
              class="w-full"
              @input="onFilterInput('Stoc', $event.target.value)"
            />
          </div>
        </template>
        <template #body="slotProps">
          <div :style="{ textAlign: alignariColoane.Stoc }">{{ slotProps.data.Stoc }}</div>
        </template>
      </Column>

      <!-- Coloana Pret -->
      <Column
        field="Pret"
        :filter="true"
        showFilterMenuIcon="false"
        sortable
        :sortFunction="sortByString"
      >
        <template #header>
          <div class="flex flex-column align-items-center gap-1">
            <span>Pret</span>
            <div class="flex gap-1">
              <input
                type="radio"
                :name="'align-pret'"
                value="left"
                v-model="alignariColoane.Pret"
              />
              <input
                type="radio"
                :name="'align-pret'"
                value="center"
                v-model="alignariColoane.Pret"
              />
              <input
                type="radio"
                :name="'align-pret'"
                value="right"
                v-model="alignariColoane.Pret"
              />
            </div>
          </div>
        </template>
        <template #filter="slotProps">
          <div class="flex flex-column gap-2">
            <InputText
              v-model="filters.Pret.value"
              placeholder="Filtru Pret"
              class="w-full"
              @input="onFilterInput('Pret', $event.target.value)"
              inputId="pret-filter"
            />
          </div>
        </template>
        <template #body="slotProps">
          <div :style="{ textAlign: alignariColoane.Pret }">{{ slotProps.data.Pret }}</div>
        </template>
      </Column>

      <Column header="Poza">
        <template #body="slotProps">
          <img
            :src="PozaPath + (slotProps.data.Poza || 'NoImage.jpeg')"
            width="50"
            height="50"
            class="border-circle"
            style="object-fit: cover"
          />
        </template>
      </Column>
      <Column header="Actiuni">
        <template #body="slotProps">
          <div class="relative">
            <!-- Buton Actiuni -->
            <Button
              type="button"
              label="Actiuni"
              icon="pi pi-bars"
              :style="{ color: '#c94f7c', borderColor: '#c94f7c' }"
              @click.stop="toggleDropdown(slotProps.data)"
              class="p-button-sm p-button-text"
            />

            <!-- Dropdown cu butoane -->
            <div
              v-if="activeDropdown === slotProps.data.Id"
              v-click-outside="() => (activeDropdown = null)"
              class="absolute left-0 mt-2 bg-white shadow-3 border border-gray-300 rounded-md p-2 z-50 w-36 flex flex-column gap-2"
              style="top: 100%; z-index: 9999"
            >
              <Button
                label="Modifica"
                class="p-button-sm w-full text-white"
                :style="{ backgroundColor: '#c94f7c', borderColor: '#c94f7c' }"
                @click="onEditDropdownClick(slotProps.data)"
              />
              <Button
                label="Sterge"
                class="p-button-sm w-full text-white"
                :style="{ backgroundColor: '#c94f7c', borderColor: '#c94f7c' }"
                @click="onDeleteDropdownClick(slotProps.data)"
              />
            </div>
          </div>
        </template>
      </Column>
    </DataTable>

    <!-- Dialog pentru Adaugare/Modificare -->
    <Dialog
      v-model:visible="showModal"
      header="Formular Produs"
      :modal="true"
      :style="{ width: '500px' }"
    >
      <div class="p-fluid formgrid grid">
        <div class="field col-12">
          <label for="denumire">Denumire</label>
          <InputText
            id="denumire"
            v-model="form.Denumire"
            :class="{ 'p-invalid': errors.Denumire }"
          />
          <small v-if="errors.Denumire" class="p-error">{{ errors.Denumire }}</small>
        </div>
        <div class="field col-12 md:col-6">
          <label for="stoc">Stoc</label>
          <InputNumber id="stoc" v-model="form.Stoc" :class="{ 'p-invalid': errors.Stoc }" />
          <small v-if="errors.Stoc" class="p-error">{{ errors.Stoc }}</small>
        </div>
        <div class="field col-12 md:col-6">
          <label for="pret">Pret</label>
          <InputNumber
            id="pret"
            v-model="form.Pret"
            :class="{ 'p-invalid': errors.Pret }"
            mode="decimal"
            :minFractionDigits="2"
            :maxFractionDigits="2"
            :useGrouping="false"
            locale="en-US"
          />
          <small v-if="errors.Pret" class="p-error">{{ errors.Pret }}</small>
        </div>
        <div class="field col-12">
          <label for="poza">Poza</label>
          <InputText id="poza" v-model="form.Poza" disabled />
          <div class="mt-2 flex items-center gap-3">
            <button type="button" @click="triggerFileInput" class="btn-select-file">
              Alege fisier
            </button>
            <span>{{ fileName }}</span>
            <input
              type="file"
              accept="image/*"
              ref="fileInput"
              @change="handleFileUpload"
              style="display: none"
            />
          </div>
        </div>
        <div class="field col-12 mt-3">
          <Button
            :label="isEdit ? 'Salveaza' : 'Adauga'"
            icon="pi pi-check"
            @click="saveProdus"
            :style="{ backgroundColor: '#c94f7c', borderColor: '#c94f7c' }"
          />
        </div>
      </div>
    </Dialog>
  </div>

  <!-- Dialog confirmare stergere -->
  <Dialog
    v-model:visible="showDeleteModal"
    modal
    :style="{ width: '35rem', boxShadow: 'none', border: 'none' }"
    class="p-4"
  >
    <template #header>
      <h3 class="m-0 text-lg font-medium">Sterge produs</h3>
    </template>

    <p class="mt-3 mb-4">
      Sunteti sigur ca doriti sa stergeti produsul
      <strong>{{ selectedProdus.Denumire }} </strong> cu identificatorul
      <strong>#{{ selectedProdus.Id }}</strong
      >?
    </p>

    <div class="mt-2 flex justify-content-end gap-2">
      <Button
        label="Sterge"
        icon="pi pi-trash"
        severity="danger"
        :style="{ backgroundColor: '#c94f7c', borderColor: '#c94f7c' }"
        @click="confirmDelete"
      />
    </div>
  </Dialog>
</template>

<script setup>
// Importam functiile si modulele necesare din Vue si biblioteci externe
import { ref, reactive, onMounted } from 'vue'
import axios from 'axios'
import { variables } from '../config'
import { FilterMatchMode } from 'primevue/api'
import { useToast } from 'primevue/usetoast'
import InputNumber from 'primevue/inputnumber'

// Importam componentele PrimeVue
import Button from 'primevue/button'
import Dialog from 'primevue/dialog'
import InputText from 'primevue/inputtext'
import DataTable from 'primevue/datatable'
import Column from 'primevue/column'

// Toast pentru notificari
const toast = useToast()

// Lista produselor afisate in tabel
const produse = ref([])

// Variabile pentru controlul starii
const showModal = ref(false)
const activeDropdown = ref(null)
const PozaPath = variables.POZA_URL

const fileInput = ref(null)
const fileName = ref('')

// Form pentru adaugare/editare produs
const form = reactive({
  Id: 0,
  Denumire: '',
  Stoc: null,
  Pret: null,
  Poza: '',
})

// Erori pentru validare formular
const errors = reactive({
  Denumire: '',
  Stoc: '',
  Pret: '',
})

// Afiseaza modalul de stergere
const showDeleteModal = ref(false)

// Produs selectat pentru stergere
const selectedProdus = reactive({
  Id: 0,
  Denumire: '',
  Stoc: '',
})

// Alinierea textului in coloanele DataTable - aliniere
const alignariColoane = ref({
  Id: 'left',
  Denumire: 'left',
  Stoc: 'left',
  Pret: 'left',
})

// Filtrele aplicate in DataTable
const filters = ref({
  Id: { value: null, matchMode: FilterMatchMode.EQUALS },
  Denumire: { value: null, matchMode: FilterMatchMode.CONTAINS },
  Stoc: { value: null, matchMode: FilterMatchMode.CONTAINS },
  Pret: { value: null, matchMode: FilterMatchMode.CONTAINS },
})

// Selecteaza fisierul de pe calculator -- nu stiu sigur daca trebe
function triggerFileInput() {
  fileInput.value?.click()
}

// Se apeleaza cand se incarca componenta pentru a obtine datele
onMounted(() => {
  refreshData()
})

// Deschide dialogul pentru adaugare
const openModal = () => {
  resetForm()
  isEdit.value = false
  showModal.value = true
}

// Comportamentul pentru butonul dropdown "Actiuni"
function toggleDropdown(row) {
  if (row === null) {
    activeDropdown.value = null
  } else {
    activeDropdown.value = activeDropdown.value === row.Id ? null : row.Id
  }
}

// Butonul "Modifica" din dropdown
const onEditDropdownClick = (produs) => {
  editProdus(produs)
  activeDropdown.value = null
}

// Butonul "Sterge" din dropdown
const onDeleteDropdownClick = (produs) => {
  deleteProdus(produs)
  activeDropdown.value = null
}

// Confirma stergerea unui produs
const confirmDelete = () => {
  axios.delete(`${variables.API_URL}produs/${selectedProdus.Id}`).then(() => {
    refreshData()
    showDeleteModal.value = false
    toast.add({
      severity: 'success',
      summary: 'Sters',
      detail: 'Produsul a fost sters cu succes.',
      life: 3000,
    })
  })
}

// Validare formular si salvare produs
const saveProdus = () => {
  if (!validateForm()) {
    toast.add({
      severity: 'error',
      summary: 'Eroare',
      detail: 'Completeaza corect toate campurile obligatorii.',
      life: 3000,
    })
    return
  }

  if (!form.Poza || form.Poza.trim() === '') {
    form.Poza = 'NoImage.jpeg'
  }

  const request =
    form.Id === 0
      ? axios.post(`${variables.API_URL}produs`, form)
      : axios.put(`${variables.API_URL}produs/${form.Id}`, form)

  request.then(() => {
    showModal.value = false
    refreshData()
    resetForm()
    toast.add({
      severity: 'success',
      summary: 'Succes',
      detail: 'Datele au fost salvate cu succes.',
      life: 3000,
    })
  })
}

// Valideaza formularul (toate campurile obligatorii)
const validateForm = () => {
  resetErrors()

  let valid = true
  const nameRegex = /^[A-Z].*$/

  if (!nameRegex.test(form.Denumire.trim())) {
    errors.Denumire = 'Numele trebuie sa inceapa cu litera mare.'
    valid = false
  }
  if (form.Stoc == null || form.Stoc < 0) {
    errors.Stoc = 'Stocul trebuie sa fie un numar pozitiv intreg.'
    valid = false
  }

  if (form.Pret == null || isNaN(form.Pret) || form.Pret <= 0) {
    errors.Pret = 'Pretul trebuie sa fie un numar pozitiv.'
    valid = false
  }

  return valid
}

// Sorteaza dupa string (pentru campuri text)
function sortByString(event) {
  event.data.sort((a, b) => {
    const valueA = a[event.field]?.toLowerCase() ?? ''
    const valueB = b[event.field]?.toLowerCase() ?? ''

    let result = 0
    if (valueA > valueB) result = 1
    else if (valueA < valueB) result = -1

    return event.order * result
  })
}

// Comportamentul pentru input filtrare
function onFilterInput(field, value) {
  filters.value[field].value = value
}

// Reseteaza mesajele de eroare din formular
const resetErrors = () => {
  errors.Denumire = ''
  errors.Stoc = ''
  errors.Pret = ''
}

//////////// de aici nu a mai fost in ordine

// Reincarca lista de produse de la API
const refreshData = () => {
  axios.get(`${variables.API_URL}produs`).then((res) => {
    produse.value = res.data
  })
}

// Reseteaza complet formularul (valori goale + fara erori)
const resetForm = () => {
  Object.assign(form, {
    Id: 0,
    Denumire: '',
    Stoc: null,
    Pret: null,
    Poza: '',
  })
  resetErrors()
}

// Deschide formularul in modul editare pentru un produs selectat
const editProdus = (pers) => {
  Object.assign(form, pers)
  resetErrors()
  isEdit.value = true
  showModal.value = true
  activeDropdown.value = null
}

// Deschide fereastra de confirmare pentru stergerea unui produs
const deleteProdus = (produs) => {
  Object.assign(selectedProdus, produs)
  showDeleteModal.value = true
}

// Gestioneaza fisierul incarcat
const handleFileUpload = (e) => {
  const file = e.target.files[0]
  if (!file) return

  const formData = new FormData()
  formData.append('file', file)

  axios
    .post(`${variables.API_URL}masini/salveazapoza`, formData, {
      headers: {
        'Content-Type': 'multipart/form-data',
      },
    })
    .then((res) => {
      form.Poza = res.data // presupunem că serverul returnează numele fișierului salvat
    })
    .catch((error) => {
      console.error('Eroare la upload poza:', error)
      // eventual afișează o notificare sau setează o eroare în UI
    })
}
// Opreste comportamentul implicit la click pe icon-ul de filtrare (placeholder)
function onFilterIconClick(event) {
  // Nu facem nimic aici, doar oprim propagarea si default-ul
}

// Sorteaza numeric valorile din coloana (manual, ascendent sau descendent)
function sortByNumber(event) {
  event.data.sort((a, b) => {
    const valueA = a[event.field] ?? 0
    const valueB = b[event.field] ?? 0

    return (valueA - valueB) * event.order
  })
}

// Indicator pentru modul de editare (true = editare, false = adaugare)
const isEdit = ref(false)
</script>

<style scoped>
/* === General === */
img.object-cover {
  object-fit: cover;
  max-width: 100%;
  height: auto;
}

/* === Mobil: ecrane sub 768px === */
@media screen and (max-width: 768px) {
  /* Titlu si buton Adauga – stivuite */
  .header-flex {
    flex-direction: column !important;
    align-items: flex-start !important;
    gap: 1rem;
  }

  .full-width-btn {
    width: 100% !important;
  }

  /* Dialoguri pe toata latimea */
  .p-dialog {
    width: 90vw !important;
    max-width: 100% !important;
  }

  /* Tabela scrollabila */
  .p-datatable-wrapper {
    overflow-x: auto !important;
  }

  /* Dropdown Actiuni */
  .dropdown-actiuni {
    max-width: 90vw !important;
  }

  /* Coloane ascunse pe mobil (optional) */
  .col-hide-mobile {
    display: none !important;
  }
}

input[type='radio'] {
  appearance: none;
  width: 10px;
  height: 10px;
  border-radius: 50%;
  border: 1px solid #999;
  background: white;
  cursor: pointer;
  outline: none;
}

input[type='radio']:checked {
  background-color: #c94f7c;
  border-color: #c94f7c;
}

/* === Tableta: 768px – 1024px === */
@media screen and (min-width: 769px) and (max-width: 1024px) {
  .p-dialog {
    width: 70vw !important;
  }

  .p-button {
    font-size: 0.9rem !important;
  }
}
</style>
