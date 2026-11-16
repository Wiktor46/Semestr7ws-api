<template>
  <div class="min-h-screen bg-slate-900 text-slate-100 flex flex-col font-sans">
    <!-- Login Screen -->
    <div v-if="!currentUser" class="flex-1 flex items-center justify-center p-4">
      <div class="bg-slate-800 border border-slate-700 rounded-xl p-8 max-w-md w-full shadow-2xl">
        <div class="flex items-center gap-3 mb-6">
          <div class="p-3 bg-blue-600/20 text-blue-400 rounded-lg">
            <svg class="w-8 h-8" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 10V3L4 14h7v7l9-11h-7z" />
            </svg>
          </div>
          <div>
            <h1 class="text-xl font-bold text-white">Panel Administracyjny</h1>
            <p class="text-xs text-slate-400">Przemienniki.net / System Zarządzania</p>
          </div>
        </div>

        <form @submit.prevent="handleLogin" class="space-y-4">
          <div v-if="loginError" class="p-3 bg-rose-500/20 border border-rose-500/50 rounded-lg text-rose-300 text-sm">
            {{ loginError }}
          </div>

          <div>
            <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">Znak wywoławczy</label>
            <input
              v-model="loginForm.callsign"
              type="text"
              placeholder="np. SP0ADMIN"
              required
              class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-2 text-white focus:outline-none focus:border-blue-500 uppercase"
            />
          </div>

          <div>
            <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">Hasło</label>
            <input
              v-model="loginForm.password"
              type="password"
              placeholder="••••••••"
              required
              class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-2 text-white focus:outline-none focus:border-blue-500"
            />
          </div>

          <button
            type="submit"
            :disabled="loginLoading"
            class="w-full bg-blue-600 hover:bg-blue-500 disabled:opacity-50 text-white font-medium py-2 rounded-lg transition"
          >
            {{ loginLoading ? 'Logowanie...' : 'Zaloguj się do panelu' }}
          </button>

          <div class="text-xs text-slate-400 text-center pt-2">
            Domyślny admin: <span class="text-blue-400 font-mono">SP0ADMIN</span> / <span class="text-blue-400 font-mono">Admin123!</span>
          </div>
        </form>
      </div>
    </div>

    <!-- Main Admin Dashboard -->
    <div v-else class="flex-1 flex flex-col">
      <!-- Navbar -->
      <header class="bg-slate-800 border-b border-slate-700 px-6 py-4 flex flex-wrap items-center justify-between gap-4">
        <div class="flex items-center gap-3">
          <div class="p-2 bg-blue-600/20 text-blue-400 rounded-lg">
            <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8.111 16.404a5.5 5.5 0 017.778 0M12 20h.01m-7.08-7.071a10 10 0 0114.142 0M1.393 9.393a15 15 0 0121.214 0" />
            </svg>
          </div>
          <div>
            <h1 class="font-bold text-white text-lg">Przemienniki - Panel Admina</h1>
            <p class="text-xs text-slate-400">Zarządzanie bazami repeaters.db i users.db</p>
          </div>
        </div>

        <!-- Navigation Tabs -->
        <nav class="flex items-center gap-2 bg-slate-900/60 p-1 rounded-xl border border-slate-700/60">
          <button
            @click="activeTab = 'repeaters'"
            :class="[
              'px-4 py-1.5 text-sm font-medium rounded-lg transition',
              activeTab === 'repeaters' ? 'bg-blue-600 text-white shadow' : 'text-slate-400 hover:text-white'
            ]"
          >
            📡 Przemienniki ({{ repeaters.length }})
          </button>
          <button
            @click="activeTab = 'proposals'"
            :class="[
              'px-4 py-1.5 text-sm font-medium rounded-lg transition relative',
              activeTab === 'proposals' ? 'bg-blue-600 text-white shadow' : 'text-slate-400 hover:text-white'
            ]"
          >
            📝 Zgłoszenia
            <span v-if="pendingProposalsCount > 0" class="ml-1.5 px-1.5 py-0.2 bg-amber-500 text-slate-950 font-bold rounded-full text-xs">
              {{ pendingProposalsCount }}
            </span>
          </button>
          <button
            @click="activeTab = 'users'"
            :class="[
              'px-4 py-1.5 text-sm font-medium rounded-lg transition',
              activeTab === 'users' ? 'bg-blue-600 text-white shadow' : 'text-slate-400 hover:text-white'
            ]"
          >
            👥 Użytkownicy ({{ users.length }})
          </button>
        </nav>

        <!-- User info & Logout -->
        <div class="flex items-center gap-3">
          <div class="text-right">
            <div class="font-mono font-bold text-sm text-blue-400">{{ currentUser.callsign }}</div>
            <div class="text-xs text-slate-400">{{ currentUser.role }} ({{ currentUser.firstName }})</div>
          </div>
          <button
            @click="handleLogout"
            class="px-3 py-1.5 bg-slate-700 hover:bg-rose-600 text-slate-200 hover:text-white text-xs font-semibold rounded-lg transition"
          >
            Wyloguj
          </button>
        </div>
      </header>

      <!-- Alert notifications -->
      <div v-if="alertMessage" class="px-6 pt-4">
        <div
          :class="[
            'p-3 rounded-lg border text-sm flex items-center justify-between',
            alertType === 'success' ? 'bg-emerald-500/20 border-emerald-500/50 text-emerald-300' : 'bg-rose-500/20 border-rose-500/50 text-rose-300'
          ]"
        >
          <span>{{ alertMessage }}</span>
          <button @click="alertMessage = ''" class="text-slate-400 hover:text-white text-xs font-bold px-2 py-0.5">✕</button>
        </div>
      </div>

      <!-- Tab Contents -->
      <main class="flex-1 p-6 overflow-auto">
        <!-- TAB 1: PRZEMIENNIKI -->
        <section v-if="activeTab === 'repeaters'" class="space-y-4">
          <!-- Filters & Actions -->
          <div class="bg-slate-800/80 border border-slate-700 p-4 rounded-xl flex flex-wrap items-center justify-between gap-3">
            <div class="flex flex-wrap items-center gap-3">
              <input
                v-model="repeaterFilters.search"
                @input="loadRepeaters"
                type="text"
                placeholder="Szukaj znaku lub QTH..."
                class="bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm text-white focus:outline-none focus:border-blue-500"
              />
              <select
                v-model="repeaterFilters.band"
                @change="loadRepeaters"
                class="bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm text-white focus:outline-none"
              >
                <option value="">Wszystkie pasma</option>
                <option value="2m">2m</option>
                <option value="70cm">70cm</option>
                <option value="6m">6m</option>
                <option value="10m">10m</option>
                <option value="23cm">23cm</option>
              </select>
              <select
                v-model="repeaterFilters.region"
                @change="loadRepeaters"
                class="bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm text-white focus:outline-none"
              >
                <option value="">Wszystkie okręgi</option>
                <option v-for="r in 9" :key="r" :value="r">Okręg {{ r }}</option>
              </select>
              <select
                v-model="repeaterFilters.mode"
                @change="loadRepeaters"
                class="bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm text-white focus:outline-none"
              >
                <option value="">Wszystkie tryby</option>
                <option value="FM">FM</option>
                <option value="DMR">DMR</option>
                <option value="C4FM">C4FM</option>
                <option value="DSTAR">DSTAR</option>
              </select>
              <select
                v-model="repeaterFilters.status"
                @change="loadRepeaters"
                class="bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm text-white focus:outline-none"
              >
                <option value="">Wszystkie statusy</option>
                <option value="aktywny">Aktywny</option>
                <option value="testowany">Testowany</option>
                <option value="nieaktywny">Nieaktywny</option>
              </select>
              <select
                v-model="repeaterFilters.network"
                @change="loadRepeaters"
                class="bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm text-white focus:outline-none"
              >
                <option value="">Wszystkie sieci</option>
                <option value="brak">Brak sieci (lokalny)</option>
                <option value="fmlink">FM Link</option>
                <option value="fmpoland">FM Poland</option>
                <option value="echolink">EchoLink</option>
                <option value="sqlink">SQ Link</option>
                <option value="minilink">MiniLink</option>
              </select>
            </div>

            <button
              @click="openRepeaterModal(null)"
              class="bg-blue-600 hover:bg-blue-500 text-white font-medium px-4 py-1.5 rounded-lg text-sm flex items-center gap-1.5 transition"
            >
              <span>+ Dodaj przemiennik</span>
            </button>
          </div>

          <!-- Repeaters Table -->
          <div class="bg-slate-800 border border-slate-700 rounded-xl overflow-x-auto shadow">
            <table class="w-full text-left text-sm">
              <thead class="bg-slate-900/70 text-slate-400 uppercase text-xs border-b border-slate-700">
                <tr>
                  <th class="p-3 font-semibold">Znak</th>
                  <th class="p-3 font-semibold">Okrąg</th>
                  <th class="p-3 font-semibold">Pasmo / Tryb</th>
                  <th class="p-3 font-semibold">Sieć</th>
                  <th class="p-3 font-semibold">Częstotliwości (TX / RX)</th>
                  <th class="p-3 font-semibold">CTCSS (TX/RX)</th>
                  <th class="p-3 font-semibold">Moc</th>
                  <th class="p-3 font-semibold">Wysokości</th>
                  <th class="p-3 font-semibold">QTH & Współrzędne</th>
                  <th class="p-3 font-semibold">Status</th>
                  <th class="p-3 font-semibold text-right">Akcje</th>
                </tr>
              </thead>
              <tbody class="divide-y divide-slate-700">
                <tr v-if="repeatersLoading">
                  <td colspan="11" class="p-8 text-center text-slate-400">Ładowanie przemienników...</td>
                </tr>
                <tr v-else-if="repeaters.length === 0">
                  <td colspan="11" class="p-8 text-center text-slate-400">Brak przemienników spełniających kryteria.</td>
                </tr>
                <tr v-for="r in repeaters" :key="r.id" class="hover:bg-slate-700/40 transition">
                  <td class="p-3 font-mono font-bold text-white">{{ r.callsign }}</td>
                  <td class="p-3">
                    <span class="px-2 py-0.5 bg-slate-700 rounded text-xs font-mono font-bold">SP{{ r.region }}</span>
                  </td>
                  <td class="p-3">
                    <span class="font-semibold text-blue-400">{{ r.band }}</span>
                    <span class="ml-1 px-1.5 py-0.5 bg-slate-900 rounded text-xs text-amber-400 font-mono">{{ r.mode }}</span>
                  </td>
                  <td class="p-3">
                    <span v-if="r.network" class="px-2 py-0.5 bg-indigo-500/20 text-indigo-300 rounded text-xs font-mono">
                      {{ r.network }}
                    </span>
                    <span v-else class="text-xs text-slate-500 italic">brak</span>
                  </td>
                  <td class="p-3 font-mono text-xs">
                    <div>TX: {{ r.txFrequency.toFixed(4) }} MHz</div>
                    <div class="text-slate-400">RX: {{ r.rxFrequency.toFixed(4) }} MHz</div>
                  </td>
                  <td class="p-3 font-mono text-xs">
                    <span v-if="r.ctcssTx || r.ctcssRx">
                      {{ r.ctcssTx || '-' }} / {{ r.ctcssRx || '-' }} Hz
                    </span>
                    <span v-else class="text-slate-500 italic">brak</span>
                  </td>
                  <td class="p-3 font-mono text-xs">{{ r.power }} W</td>
                  <td class="p-3 text-xs">
                    <div v-if="r.altitudeMasl !== null">{{ r.altitudeMasl }} m n.p.m.</div>
                    <div v-else class="text-slate-500 italic">n.p.m.: brak</div>
                    <div v-if="r.heightAgl !== null" class="text-slate-400">{{ r.heightAgl }} m n.p.g.</div>
                    <div v-else class="text-slate-500 italic">n.p.g.: brak</div>
                  </td>
                  <td class="p-3 text-xs max-w-xs">
                    <div class="font-medium text-slate-200 truncate">{{ r.qth }}</div>
                    <div class="text-slate-400 font-mono text-[11px]">{{ r.latitude.toFixed(4) }}, {{ r.longitude.toFixed(4) }}</div>
                  </td>
                  <td class="p-3">
                    <span
                      :class="[
                        'px-2 py-0.5 rounded text-xs font-semibold uppercase',
                        r.status === 'aktywny' ? 'bg-emerald-500/20 text-emerald-400' :
                        r.status === 'testowany' ? 'bg-amber-500/20 text-amber-400' : 'bg-rose-500/20 text-rose-400'
                      ]"
                    >
                      {{ r.status }}
                    </span>
                  </td>
                  <td class="p-3 text-right space-x-1 whitespace-nowrap">
                    <button
                      @click="openRepeaterModal(r)"
                      class="px-2 py-1 bg-slate-700 hover:bg-blue-600 rounded text-xs transition"
                    >
                      Edytuj
                    </button>
                    <button
                      @click="confirmDeleteRepeater(r)"
                      class="px-2 py-1 bg-slate-700 hover:bg-rose-600 rounded text-xs transition"
                    >
                      Usuń
                    </button>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </section>

        <!-- TAB 2: ZGŁOSZENIA -->
        <section v-if="activeTab === 'proposals'" class="space-y-4">
          <!-- Filters -->
          <div class="bg-slate-800/80 border border-slate-700 p-4 rounded-xl flex items-center justify-between">
            <div class="flex items-center gap-3">
              <span class="text-xs font-semibold text-slate-400 uppercase">Filtruj status:</span>
              <select
                v-model="proposalStatusFilter"
                @change="loadProposals"
                class="bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm text-white focus:outline-none"
              >
                <option value="">Wszystkie zgłoszenia</option>
                <option value="oczekujące">Oczekujące</option>
                <option value="zatwierdzone">Zatwierdzone</option>
                <option value="odrzucone">Odrzucone</option>
              </select>
            </div>
            <button
              @click="loadProposals"
              class="px-3 py-1.5 bg-slate-700 hover:bg-slate-600 rounded-lg text-xs font-medium transition"
            >
              Odśwież
            </button>
          </div>

          <!-- Proposals Table -->
          <div class="bg-slate-800 border border-slate-700 rounded-xl overflow-x-auto shadow">
            <table class="w-full text-left text-sm">
              <thead class="bg-slate-900/70 text-slate-400 uppercase text-xs border-b border-slate-700">
                <tr>
                  <th class="p-3 font-semibold">ID</th>
                  <th class="p-3 font-semibold">Proponowany znak</th>
                  <th class="p-3 font-semibold">Zgłaszający</th>
                  <th class="p-3 font-semibold">Pasmo & Tryb</th>
                  <th class="p-3 font-semibold">TX / RX</th>
                  <th class="p-3 font-semibold">CTCSS</th>
                  <th class="p-3 font-semibold">Wysokości</th>
                  <th class="p-3 font-semibold">QTH</th>
                  <th class="p-3 font-semibold">Status</th>
                  <th class="p-3 font-semibold">Komentarz / Notatka</th>
                  <th class="p-3 font-semibold text-right">Decyzja</th>
                </tr>
              </thead>
              <tbody class="divide-y divide-slate-700">
                <tr v-if="proposalsLoading">
                  <td colspan="11" class="p-8 text-center text-slate-400">Ładowanie zgłoszeń...</td>
                </tr>
                <tr v-else-if="proposals.length === 0">
                  <td colspan="11" class="p-8 text-center text-slate-400">Brak zgłoszeń.</td>
                </tr>
                <tr v-for="p in proposals" :key="p.id" class="hover:bg-slate-700/40 transition">
                  <td class="p-3 font-mono text-xs text-slate-400">#{{ p.id }}</td>
                  <td class="p-3 font-mono font-bold text-white">
                    {{ p.callsign }}
                    <span class="text-xs text-slate-400 block font-normal">Okręg: SP{{ p.region }}</span>
                  </td>
                  <td class="p-3">
                    <span class="font-mono text-xs font-bold text-blue-400">{{ p.submittedByCallsign }}</span>
                    <span class="text-[11px] text-slate-400 block">{{ formatDate(p.submittedAt) }}</span>
                  </td>
                  <td class="p-3">
                    <span class="font-semibold text-blue-400">{{ p.band }}</span>
                    <span class="ml-1 px-1.5 py-0.5 bg-slate-900 rounded text-xs text-amber-400 font-mono">{{ p.mode }}</span>
                    <span v-if="p.network" class="block text-xs text-indigo-400 mt-0.5">{{ p.network }}</span>
                  </td>
                  <td class="p-3 font-mono text-xs">
                    <div>TX: {{ p.txFrequency.toFixed(4) }}</div>
                    <div>RX: {{ p.rxFrequency.toFixed(4) }}</div>
                  </td>
                  <td class="p-3 font-mono text-xs">
                    {{ p.ctcssTx || '-' }} / {{ p.ctcssRx || '-' }} Hz
                  </td>
                  <td class="p-3 text-xs">
                    <div>{{ p.altitudeMasl !== null ? p.altitudeMasl + ' m npm' : 'npm: brak' }}</div>
                    <div class="text-slate-400">{{ p.heightAgl !== null ? p.heightAgl + ' m npg' : 'npg: brak' }}</div>
                  </td>
                  <td class="p-3 text-xs max-w-xs">
                    <div class="font-medium text-slate-200 truncate">{{ p.qth }}</div>
                    <div class="text-slate-400 font-mono text-[11px]">{{ p.latitude.toFixed(4) }}, {{ p.longitude.toFixed(4) }}</div>
                  </td>
                  <td class="p-3">
                    <span
                      :class="[
                        'px-2 py-0.5 rounded text-xs font-semibold uppercase',
                        p.status === 'zatwierdzone' ? 'bg-emerald-500/20 text-emerald-400' :
                        p.status === 'oczekujące' ? 'bg-amber-500/20 text-amber-400' : 'bg-rose-500/20 text-rose-400'
                      ]"
                    >
                      {{ p.status }}
                    </span>
                  </td>
                  <td class="p-3 text-xs max-w-xs">
                    <div v-if="p.comment" class="text-slate-300 italic">"{{ p.comment }}"</div>
                    <div v-if="p.reviewNote" class="text-amber-300 text-[11px] mt-1">Notatka: {{ p.reviewNote }}</div>
                  </td>
                  <td class="p-3 text-right space-x-1 whitespace-nowrap">
                    <template v-if="p.status === 'oczekujące'">
                      <button
                        @click="openReviewModal(p, 'approve')"
                        class="px-2.5 py-1 bg-emerald-600 hover:bg-emerald-500 text-white rounded text-xs font-semibold transition"
                      >
                        Zatwierdź
                      </button>
                      <button
                        @click="openReviewModal(p, 'reject')"
                        class="px-2.5 py-1 bg-rose-600 hover:bg-rose-500 text-white rounded text-xs font-semibold transition"
                      >
                        Odrzuć
                      </button>
                    </template>
                    <span v-else class="text-xs text-slate-500 italic">Rozpatrzone</span>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </section>

        <!-- TAB 3: UŻYTKOWNICY -->
        <section v-if="activeTab === 'users'" class="space-y-4">
          <div class="bg-slate-800/80 border border-slate-700 p-4 rounded-xl flex items-center justify-between">
            <div class="text-xs text-slate-400">
              Użytkownicy zarejestrowani w bazie <span class="text-blue-400 font-mono">users.db</span>
            </div>
            <button
              @click="loadUsers"
              class="px-3 py-1.5 bg-slate-700 hover:bg-slate-600 rounded-lg text-xs font-medium transition"
            >
              Odśwież
            </button>
          </div>

          <!-- Users Table -->
          <div class="bg-slate-800 border border-slate-700 rounded-xl overflow-x-auto shadow">
            <table class="w-full text-left text-sm">
              <thead class="bg-slate-900/70 text-slate-400 uppercase text-xs border-b border-slate-700">
                <tr>
                  <th class="p-3 font-semibold">ID</th>
                  <th class="p-3 font-semibold">Znak</th>
                  <th class="p-3 font-semibold">Imię i Nazwisko</th>
                  <th class="p-3 font-semibold">QTH</th>
                  <th class="p-3 font-semibold">Rola</th>
                  <th class="p-3 font-semibold">Data rejestracji</th>
                  <th class="p-3 font-semibold text-right">Akcje</th>
                </tr>
              </thead>
              <tbody class="divide-y divide-slate-700">
                <tr v-if="usersLoading">
                  <td colspan="7" class="p-8 text-center text-slate-400">Ładowanie użytkowników...</td>
                </tr>
                <tr v-else-if="users.length === 0">
                  <td colspan="7" class="p-8 text-center text-slate-400">Brak zarejestrowanych użytkowników.</td>
                </tr>
                <tr v-for="u in users" :key="u.id" class="hover:bg-slate-700/40 transition">
                  <td class="p-3 font-mono text-xs text-slate-400">#{{ u.id }}</td>
                  <td class="p-3 font-mono font-bold text-white text-base">{{ u.callsign }}</td>
                  <td class="p-3 font-medium">{{ u.firstName }} {{ u.lastName }}</td>
                  <td class="p-3 text-xs text-slate-300 font-mono">{{ u.qth }}</td>
                  <td class="p-3">
                    <span
                      :class="[
                        'px-2 py-0.5 rounded text-xs font-semibold uppercase',
                        u.role === 'Admin' ? 'bg-purple-500/20 text-purple-400 border border-purple-500/40' : 'bg-slate-700 text-slate-300'
                      ]"
                    >
                      {{ u.role }}
                    </span>
                  </td>
                  <td class="p-3 text-xs text-slate-400">{{ formatDate(u.createdAt) }}</td>
                  <td class="p-3 text-right space-x-1 whitespace-nowrap">
                    <button
                      @click="openUserModal(u)"
                      class="px-2 py-1 bg-slate-700 hover:bg-blue-600 rounded text-xs transition"
                    >
                      Edytuj / Rola
                    </button>
                    <button
                      v-if="u.id !== currentUser.id"
                      @click="confirmDeleteUser(u)"
                      class="px-2 py-1 bg-slate-700 hover:bg-rose-600 rounded text-xs transition"
                    >
                      Usuń
                    </button>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </section>
      </main>

      <!-- MODAL: ADD / EDIT REPEATER -->
      <div v-if="showRepeaterModal" class="fixed inset-0 bg-black/70 flex items-center justify-center p-4 z-50 overflow-y-auto">
        <div class="bg-slate-800 border border-slate-700 rounded-xl p-6 max-w-2xl w-full my-8 shadow-2xl">
          <div class="flex items-center justify-between border-b border-slate-700 pb-3 mb-4">
            <h3 class="font-bold text-lg text-white">
              {{ editingRepeaterId ? 'Edytuj przemiennik' : 'Dodaj nowy przemiennik' }}
            </h3>
            <button @click="showRepeaterModal = false" class="text-slate-400 hover:text-white font-bold">✕</button>
          </div>

          <form @submit.prevent="saveRepeater" class="space-y-4">
            <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div>
                <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">Znak wywoławczy *</label>
                <input
                  v-model="repeaterForm.callsign"
                  required
                  placeholder="np. SR5WA"
                  class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm uppercase focus:outline-none focus:border-blue-500"
                />
              </div>

              <div>
                <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">Okrąg (1-9) *</label>
                <input
                  v-model.number="repeaterForm.region"
                  type="number"
                  min="1"
                  max="9"
                  required
                  class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500"
                />
              </div>

              <div>
                <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">Pasmo *</label>
                <select
                  v-model="repeaterForm.band"
                  required
                  class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500"
                >
                  <option value="2m">2m</option>
                  <option value="70cm">70cm</option>
                  <option value="6m">6m</option>
                  <option value="10m">10m</option>
                  <option value="23cm">23cm</option>
                </select>
              </div>

              <div>
                <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">Tryb emisji *</label>
                <select
                  v-model="repeaterForm.mode"
                  required
                  class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500"
                >
                  <option value="FM">FM</option>
                  <option value="DMR">DMR</option>
                  <option value="C4FM">C4FM</option>
                  <option value="DSTAR">DSTAR</option>
                </select>
              </div>

              <div>
                <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">Sieć</label>
                <select
                  v-model="repeaterForm.network"
                  class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500"
                >
                  <option :value="null">Brak (lokalny)</option>
                  <option value="fmlink">FM Link</option>
                  <option value="fmpoland">FM Poland</option>
                  <option value="echolink">EchoLink</option>
                  <option value="sqlink">SQ Link</option>
                  <option value="minilink">MiniLink</option>
                </select>
              </div>

              <div>
                <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">Status</label>
                <select
                  v-model="repeaterForm.status"
                  class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500"
                >
                  <option value="aktywny">Aktywny</option>
                  <option value="testowany">Testowany</option>
                  <option value="nieaktywny">Nieaktywny</option>
                </select>
              </div>

              <div>
                <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">RX Częstotliwość (MHz) *</label>
                <input
                  v-model.number="repeaterForm.rxFrequency"
                  type="number"
                  step="0.0001"
                  required
                  class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500"
                />
              </div>

              <div>
                <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">TX Częstotliwość (MHz) *</label>
                <input
                  v-model.number="repeaterForm.txFrequency"
                  type="number"
                  step="0.0001"
                  required
                  class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500"
                />
              </div>

              <div>
                <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">Moc (W) (1-15) *</label>
                <input
                  v-model.number="repeaterForm.power"
                  type="number"
                  min="1"
                  max="15"
                  required
                  class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500"
                />
              </div>

              <div>
                <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">CTCSS RX (Hz)</label>
                <input
                  v-model.number="repeaterForm.ctcssRx"
                  type="number"
                  step="0.1"
                  placeholder="np. 94.8 lub puste"
                  class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500"
                />
              </div>

              <div>
                <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">CTCSS TX (Hz)</label>
                <input
                  v-model.number="repeaterForm.ctcssTx"
                  type="number"
                  step="0.1"
                  placeholder="np. 94.8 lub puste"
                  class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500"
                />
              </div>

              <div>
                <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">Wysokość n.p.m. (m)</label>
                <input
                  v-model.number="repeaterForm.altitudeMasl"
                  type="number"
                  step="0.1"
                  placeholder="np. 1362 lub puste"
                  class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500"
                />
              </div>

              <div>
                <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">Wysokość anteny n.p.g. (m)</label>
                <input
                  v-model.number="repeaterForm.heightAgl"
                  type="number"
                  step="0.1"
                  placeholder="np. 6 lub puste"
                  class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500"
                />
              </div>

              <div>
                <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">Szerokość geogr. (Lat) *</label>
                <input
                  v-model.number="repeaterForm.latitude"
                  type="number"
                  step="0.0001"
                  required
                  placeholder="np. 52.2319"
                  class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500"
                />
              </div>

              <div>
                <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">Długość geogr. (Lon) *</label>
                <input
                  v-model.number="repeaterForm.longitude"
                  type="number"
                  step="0.0001"
                  required
                  placeholder="np. 21.0067"
                  class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500"
                />
              </div>
            </div>

            <div>
              <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">QTH / Lokalizacja *</label>
              <input
                v-model="repeaterForm.qth"
                required
                placeholder="np. Warszawa PKiN (KO02ne)"
                class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500"
              />
            </div>

            <div class="flex justify-end gap-2 pt-4 border-t border-slate-700">
              <button
                type="button"
                @click="showRepeaterModal = false"
                class="px-4 py-2 bg-slate-700 hover:bg-slate-600 rounded-lg text-sm transition"
              >
                Anuluj
              </button>
              <button
                type="submit"
                :disabled="modalSaving"
                class="px-5 py-2 bg-blue-600 hover:bg-blue-500 disabled:opacity-50 text-white rounded-lg text-sm font-semibold transition"
              >
                {{ modalSaving ? 'Zapisywanie...' : 'Zapisz przemiennik' }}
              </button>
            </div>
          </form>
        </div>
      </div>

      <!-- MODAL: REVIEW PROPOSAL -->
      <div v-if="showReviewModal" class="fixed inset-0 bg-black/70 flex items-center justify-center p-4 z-50">
        <div class="bg-slate-800 border border-slate-700 rounded-xl p-6 max-w-md w-full shadow-2xl">
          <h3 class="font-bold text-lg text-white mb-2">
            {{ reviewAction === 'approve' ? 'Zatwierdź zgłoszenie' : 'Odrzuć zgłoszenie' }}
          </h3>
          <p class="text-sm text-slate-300 mb-4">
            Przemiennik: <span class="font-mono font-bold text-blue-400">{{ activeProposal?.callsign }}</span>
            (zgłoszony przez {{ activeProposal?.submittedByCallsign }})
          </p>

          <div v-if="reviewAction === 'approve'" class="text-xs text-emerald-400 bg-emerald-500/10 p-2.5 rounded-lg border border-emerald-500/30 mb-4">
            Zatwierdzenie automatycznie utworzy nowy wpis w bazie <span class="font-mono">repeaters.db</span>!
          </div>

          <div class="mb-4">
            <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">Notatka / Uzasadnienie (opcjonalnie)</label>
            <textarea
              v-model="reviewNote"
              rows="3"
              placeholder="np. Zweryfikowano w wykazie UKE..."
              class="w-full bg-slate-900 border border-slate-700 rounded-lg p-2.5 text-sm focus:outline-none focus:border-blue-500"
            ></textarea>
          </div>

          <div class="flex justify-end gap-2">
            <button
              @click="showReviewModal = false"
              class="px-4 py-2 bg-slate-700 hover:bg-slate-600 rounded-lg text-sm transition"
            >
              Anuluj
            </button>
            <button
              @click="executeReview"
              :disabled="modalSaving"
              :class="[
                'px-4 py-2 text-white font-semibold rounded-lg text-sm transition',
                reviewAction === 'approve' ? 'bg-emerald-600 hover:bg-emerald-500' : 'bg-rose-600 hover:bg-rose-500'
              ]"
            >
              {{ modalSaving ? 'Przetwarzanie...' : (reviewAction === 'approve' ? 'Potwierdź i zatwierdź' : 'Potwierdź i odrzuć') }}
            </button>
          </div>
        </div>
      </div>

      <!-- MODAL: EDIT USER -->
      <div v-if="showUserModal" class="fixed inset-0 bg-black/70 flex items-center justify-center p-4 z-50">
        <div class="bg-slate-800 border border-slate-700 rounded-xl p-6 max-w-md w-full shadow-2xl">
          <div class="flex items-center justify-between border-b border-slate-700 pb-3 mb-4">
            <h3 class="font-bold text-lg text-white">Edytuj użytkownika</h3>
            <button @click="showUserModal = false" class="text-slate-400 hover:text-white font-bold">✕</button>
          </div>

          <form @submit.prevent="saveUser" class="space-y-4">
            <div>
              <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">Znak</label>
              <input
                :value="editingUser?.callsign"
                disabled
                class="w-full bg-slate-950 border border-slate-800 rounded-lg px-3 py-1.5 text-sm font-mono text-slate-400 cursor-not-allowed"
              />
            </div>

            <div>
              <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">Rola *</label>
              <select
                v-model="userForm.role"
                required
                class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500 font-semibold"
              >
                <option value="User">User (Zwykły krótkofalowiec)</option>
                <option value="Admin">Admin (Administrator)</option>
              </select>
            </div>

            <div>
              <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">Imię *</label>
              <input
                v-model="userForm.firstName"
                required
                class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500"
              />
            </div>

            <div>
              <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">Nazwisko *</label>
              <input
                v-model="userForm.lastName"
                required
                class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500"
              />
            </div>

            <div>
              <label class="block text-xs font-semibold text-slate-300 uppercase mb-1">QTH *</label>
              <input
                v-model="userForm.qth"
                required
                class="w-full bg-slate-900 border border-slate-700 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:border-blue-500"
              />
            </div>

            <div class="flex justify-end gap-2 pt-4 border-t border-slate-700">
              <button
                type="button"
                @click="showUserModal = false"
                class="px-4 py-2 bg-slate-700 hover:bg-slate-600 rounded-lg text-sm transition"
              >
                Anuluj
              </button>
              <button
                type="submit"
                :disabled="modalSaving"
                class="px-5 py-2 bg-blue-600 hover:bg-blue-500 disabled:opacity-50 text-white rounded-lg text-sm font-semibold transition"
              >
                {{ modalSaving ? 'Zapisywanie...' : 'Zapisz zmiany' }}
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { api, getStoredUser, setStoredUser, getToken } from './api'

// State
const currentUser = ref(getStoredUser())
const activeTab = ref('repeaters')
const alertMessage = ref('')
const alertType = ref('success')

// Login form
const loginLoading = ref(false)
const loginError = ref('')
const loginForm = reactive({
  callsign: 'SP0ADMIN',
  password: ''
})

// Repeaters state
const repeaters = ref([])
const repeatersLoading = ref(false)
const repeaterFilters = reactive({
  search: '',
  band: '',
  region: '',
  mode: '',
  status: '',
  network: ''
})

// Proposals state
const proposals = ref([])
const proposalsLoading = ref(false)
const proposalStatusFilter = ref('')

// Users state
const users = ref([])
const usersLoading = ref(false)

// Modals
const showRepeaterModal = ref(false)
const editingRepeaterId = ref(null)
const modalSaving = ref(false)
const repeaterForm = reactive({
  callsign: '',
  region: 5,
  band: '2m',
  mode: 'FM',
  network: null,
  status: 'aktywny',
  rxFrequency: 145.6000,
  txFrequency: 145.0000,
  power: 15,
  ctcssRx: null,
  ctcssTx: null,
  altitudeMasl: null,
  heightAgl: null,
  latitude: 52.2319,
  longitude: 21.0067,
  qth: ''
})

const showReviewModal = ref(false)
const activeProposal = ref(null)
const reviewAction = ref('approve')
const reviewNote = ref('')

const showUserModal = ref(false)
const editingUser = ref(null)
const userForm = reactive({
  firstName: '',
  lastName: '',
  qth: '',
  role: 'User'
})

// Computed
const pendingProposalsCount = computed(() => {
  return proposals.value.filter(p => p.status === 'oczekujące').length
})

// Helper methods
const showAlert = (msg, type = 'success') => {
  alertMessage.value = msg
  alertType.value = type
  setTimeout(() => {
    if (alertMessage.value === msg) alertMessage.value = ''
  }, 4000)
}

const formatDate = (isoString) => {
  if (!isoString) return '-'
  try {
    const d = new Date(isoString)
    return d.toLocaleDateString('pl-PL', { day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit' })
  } catch {
    return isoString
  }
}

// Auth methods
const handleLogin = async () => {
  loginLoading.value = true
  loginError.value = ''
  try {
    const data = await api.login(loginForm.callsign, loginForm.password)
    currentUser.value = data
    showAlert(`Witaj w panelu, ${data.callsign}!`)
    loadAllData()
  } catch (err) {
    loginError.value = err.message || 'Błąd logowania. Sprawdź znak i hasło.'
  } finally {
    loginLoading.value = false
  }
}

const handleLogout = () => {
  api.logout()
  currentUser.value = null
  repeaters.value = []
  proposals.value = []
  users.value = []
}

// Data loaders
const loadRepeaters = async () => {
  repeatersLoading.value = true
  try {
    repeaters.value = await api.getRepeaters(repeaterFilters)
  } catch (err) {
    showAlert(err.message, 'error')
  } finally {
    repeatersLoading.value = false
  }
}

const loadProposals = async () => {
  proposalsLoading.value = true
  try {
    proposals.value = await api.getProposals(proposalStatusFilter.value)
  } catch (err) {
    showAlert(err.message, 'error')
  } finally {
    proposalsLoading.value = false
  }
}

const loadUsers = async () => {
  usersLoading.value = true
  try {
    users.value = await api.getUsers()
  } catch (err) {
    showAlert(err.message, 'error')
  } finally {
    usersLoading.value = false
  }
}

const loadAllData = () => {
  loadRepeaters()
  loadProposals()
  loadUsers()
}

// Repeater actions
const openRepeaterModal = (rep) => {
  if (rep) {
    editingRepeaterId.value = rep.id
    repeaterForm.callsign = rep.callsign
    repeaterForm.region = rep.region
    repeaterForm.band = rep.band
    repeaterForm.mode = rep.mode
    repeaterForm.network = rep.network || null
    repeaterForm.status = rep.status
    repeaterForm.rxFrequency = rep.rxFrequency
    repeaterForm.txFrequency = rep.txFrequency
    repeaterForm.power = rep.power
    repeaterForm.ctcssRx = rep.ctcssRx
    repeaterForm.ctcssTx = rep.ctcssTx
    repeaterForm.altitudeMasl = rep.altitudeMasl
    repeaterForm.heightAgl = rep.heightAgl
    repeaterForm.latitude = rep.latitude
    repeaterForm.longitude = rep.longitude
    repeaterForm.qth = rep.qth
  } else {
    editingRepeaterId.value = null
    repeaterForm.callsign = ''
    repeaterForm.region = 5
    repeaterForm.band = '2m'
    repeaterForm.mode = 'FM'
    repeaterForm.network = null
    repeaterForm.status = 'aktywny'
    repeaterForm.rxFrequency = 145.6000
    repeaterForm.txFrequency = 145.0000
    repeaterForm.power = 15
    repeaterForm.ctcssRx = null
    repeaterForm.ctcssTx = null
    repeaterForm.altitudeMasl = null
    repeaterForm.heightAgl = null
    repeaterForm.latitude = 52.2319
    repeaterForm.longitude = 21.0067
    repeaterForm.qth = ''
  }
  showRepeaterModal.value = true
}

const saveRepeater = async () => {
  modalSaving.value = true
  try {
    const payload = { ...repeaterForm }
    if (editingRepeaterId.value) {
      await api.updateRepeater(editingRepeaterId.value, payload)
      showAlert(`Zaktualizowano przemiennik ${payload.callsign}`)
    } else {
      await api.createRepeater(payload)
      showAlert(`Dodano przemiennik ${payload.callsign}`)
    }
    showRepeaterModal.value = false
    loadRepeaters()
  } catch (err) {
    showAlert(err.message, 'error')
  } finally {
    modalSaving.value = false
  }
}

const confirmDeleteRepeater = async (rep) => {
  if (confirm(`Czy na pewno chcesz usunąć przemiennik ${rep.callsign}?`)) {
    try {
      await api.deleteRepeater(rep.id)
      showAlert(`Usunięto przemiennik ${rep.callsign}`)
      loadRepeaters()
    } catch (err) {
      showAlert(err.message, 'error')
    }
  }
}

// Proposal actions
const openReviewModal = (proposal, action) => {
  activeProposal.value = proposal
  reviewAction.value = action
  reviewNote.value = ''
  showReviewModal.value = true
}

const executeReview = async () => {
  modalSaving.value = true
  try {
    await api.reviewProposal(activeProposal.value.id, reviewAction.value, reviewNote.value)
    showAlert(reviewAction.value === 'approve' ? 'Zgłoszenie zatwierdzone i dodane do przemienników!' : 'Zgłoszenie odrzucone')
    showReviewModal.value = false
    loadProposals()
    if (reviewAction.value === 'approve') {
      loadRepeaters()
    }
  } catch (err) {
    showAlert(err.message, 'error')
  } finally {
    modalSaving.value = false
  }
}

// User actions
const openUserModal = (user) => {
  editingUser.value = user
  userForm.firstName = user.firstName
  userForm.lastName = user.lastName
  userForm.qth = user.qth
  userForm.role = user.role
  showUserModal.value = true
}

const saveUser = async () => {
  modalSaving.value = true
  try {
    await api.updateUser(editingUser.value.id, { ...userForm })
    showAlert(`Zaktualizowano dane użytkownika ${editingUser.value.callsign}`)
    showUserModal.value = false
    loadUsers()
  } catch (err) {
    showAlert(err.message, 'error')
  } finally {
    modalSaving.value = false
  }
}

const confirmDeleteUser = async (user) => {
  if (confirm(`Czy na pewno chcesz usunąć użytkownika ${user.callsign}?`)) {
    try {
      await api.deleteUser(user.id)
      showAlert(`Usunięto użytkownika ${user.callsign}`)
      loadUsers()
    } catch (err) {
      showAlert(err.message, 'error')
    }
  }
}

// Lifecycle
onMounted(() => {
  if (getToken()) {
    api.getCurrentUser()
      .then(u => {
        currentUser.value = u
        setStoredUser(u)
        loadAllData()
      })
      .catch(() => {
        handleLogout()
      })
  }

  window.addEventListener('auth-expired', () => {
    currentUser.value = null
    showAlert('Sesja wygasła. Zaloguj się ponownie.', 'error')
  })
})
</script>
