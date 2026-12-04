const API = "/api/bitkiler";

function htmlKacis(metin) {
    if (!metin) return "";
    return String(metin)
        .replace(/&/g, "&amp;")
        .replace(/</g, "&lt;")
        .replace(/>/g, "&gt;")
        .replace(/"/g, "&quot;");
}

function tarihFormat(iso) {
    if (!iso) return "";
    const [yil, ay, gun] = iso.split("-");
    return `${gun}.${ay}.${yil}`;
}

function bugunIso() {
    const d = new Date();
    const ay = String(d.getMonth() + 1).padStart(2, "0");
    const gun = String(d.getDate()).padStart(2, "0");
    return `${d.getFullYear()}-${ay}-${gun}`;
}

function kalanMetinOlustur(kalanGun) {
    if (kalanGun < 0) return `${Math.abs(kalanGun)} gün gecikti`;
    if (kalanGun === 0) return "Bugün sulanmalı";
    if (kalanGun === 1) return "Yarın sulanacak";
    return `${kalanGun} gün sonra`;
}

function mesajGoster(metin, hataMi = false) {
    const kutu = document.getElementById("mesaj");
    if (!kutu) return;
    kutu.textContent = metin;
    kutu.className = `mesaj ${hataMi ? "mesaj-hata" : "mesaj-basari"}`;
}

async function sayfaListeBaslat() {
    const form = document.getElementById("filtre-formu");
    const temizleBtn = document.getElementById("filtre-temizle");

    async function yukle() {
        const arama = document.getElementById("arama").value.trim();
        const konum = document.getElementById("konum").value;
        const durum = document.getElementById("durum").value;

        const params = new URLSearchParams();
        if (arama) params.set("arama", arama);
        if (konum) params.set("konum", konum);
        if (durum) params.set("durum", durum);

        const yanit = await fetch(`${API}?${params.toString()}`);
        const veri = await yanit.json();

        document.getElementById("ozet-toplam").textContent = veri.ozet.toplamBitki;
        document.getElementById("ozet-geciken").textContent = veri.ozet.gecikenSayisi;
        document.getElementById("ozet-bugun").textContent = veri.ozet.bugunSulanacakSayisi;
        document.getElementById("ozet-duzenli").textContent = veri.ozet.saglikliSayisi;

        const konumSelect = document.getElementById("konum");
        const oncekiKonum = konumSelect.value;
        konumSelect.innerHTML = `<option value="">Tüm Konumlar</option>` +
            veri.konumlar.map(k => `<option value="${htmlKacis(k)}">${htmlKacis(k)}</option>`).join("");
        konumSelect.value = oncekiKonum;

        const liste = document.getElementById("bitki-listesi");
        if (veri.bitkiler.length === 0) {
            liste.innerHTML = `<div class="bos-mesaj">Gösterilecek bitki bulunamadı.</div>`;
            return;
        }

        liste.innerHTML = veri.bitkiler.map(b => `
            <article class="bitki-kart">
                <div class="kart-ust">
                    <div>
                        <a href="/detay.html?id=${b.id}" class="kart-baslik">${htmlKacis(b.ad)}</a>
                        <div class="kart-alt">${htmlKacis(b.tur)}</div>
                    </div>
                    <span class="durum durum-${b.durum}">${htmlKacis(b.durumEtiket)}</span>
                </div>

                <div class="etiket-satir">
                    ${htmlKacis(b.konum)} &middot; ${htmlKacis(b.isikEtiket)} &middot; ${htmlKacis(b.kategoriEtiket)}
                </div>

                <div class="bilgi-tablo">
                    <div class="bilgi-satir">
                        <span>Son sulama</span>
                        <span>${tarihFormat(b.sonSulamaTarihi)}</span>
                    </div>
                    <div class="bilgi-satir">
                        <span>Sonraki sulama</span>
                        <strong>${kalanMetinOlustur(b.kalanGun)}</strong>
                    </div>
                    <div class="bilgi-satir">
                        <span>Periyot</span>
                        <span>Her ${b.sulamaAraligiGun} günde bir</span>
                    </div>
                </div>

                ${b.notlar ? `<p class="kart-not">${htmlKacis(b.notlar)}</p>` : ""}

                <div class="kart-aksiyon">
                    <button type="button" class="buton buton-sula" data-sula-id="${b.id}">Sulandı İşaretle</button>
                    <a href="/detay.html?id=${b.id}" class="buton">Detay</a>
                </div>
            </article>
        `).join("");

        liste.querySelectorAll("[data-sula-id]").forEach(btn => {
            btn.addEventListener("click", async () => {
                const id = btn.getAttribute("data-sula-id");
                const r = await fetch(`${API}/${id}/sula`, { method: "POST" });
                if (r.ok) {
                    mesajGoster("Sulama kaydı işlendi.");
                    yukle();
                }
            });
        });
    }

    form.addEventListener("submit", e => {
        e.preventDefault();
        yukle();
    });

    temizleBtn.addEventListener("click", () => {
        document.getElementById("arama").value = "";
        document.getElementById("konum").value = "";
        document.getElementById("durum").value = "";
        yukle();
    });

    yukle();
}

async function sayfaDetayBaslat() {
    const id = new URLSearchParams(window.location.search).get("id");
    if (!id) {
        window.location.href = "/";
        return;
    }

    document.getElementById("bakim-tarih").value = bugunIso();

    async function yukle() {
        const yanit = await fetch(`${API}/${id}`);
        if (!yanit.ok) {
            mesajGoster("Bitki kaydı bulunamadı.", true);
            return;
        }

        const b = await yanit.json();
        document.title = `${b.ad} - Bitki Takip`;

        document.getElementById("bitki-detay-kutusu").innerHTML = `
            <div class="kart-ust">
                <div>
                    <h1>${htmlKacis(b.ad)}</h1>
                    <div class="kart-alt">${htmlKacis(b.tur)} &middot; ${htmlKacis(b.kategoriEtiket)}</div>
                </div>
                <span class="durum durum-${b.durum}">${htmlKacis(b.durumEtiket)}</span>
            </div>

            <div class="detay-bilgiler">
                <div class="detay-oge">
                    <span>Konum</span>
                    <strong>${htmlKacis(b.konum)}</strong>
                </div>
                <div class="detay-oge">
                    <span>Işık İhtiyacı</span>
                    <strong>${htmlKacis(b.isikEtiket)}</strong>
                </div>
                <div class="detay-oge">
                    <span>Sulama Sıklığı</span>
                    <strong>Her ${b.sulamaAraligiGun} günde bir</strong>
                </div>
                <div class="detay-oge">
                    <span>Sonraki Sulama</span>
                    <strong>${tarihFormat(b.sonrakiSulamaTarihi)} (${kalanMetinOlustur(b.kalanGun)})</strong>
                </div>
            </div>

            ${b.notlar ? `<p class="kart-not" style="margin-bottom:14px;">${htmlKacis(b.notlar)}</p>` : ""}

            <div class="detay-aksiyon">
                <button type="button" id="hizli-sula" class="buton buton-ana">Bugün Sulandı İşaretle</button>
                <a href="/form.html?id=${b.id}" class="buton">Düzenle</a>
                <button type="button" id="bitki-sil" class="buton buton-sil">Sil</button>
            </div>
        `;

        const gecmisUl = document.getElementById("bakim-gecmisi");
        if (!b.bakimGecmisi || b.bakimGecmisi.length === 0) {
            gecmisUl.innerHTML = `<li class="kart-alt">Henüz bakım kaydı yok.</li>`;
        } else {
            gecmisUl.innerHTML = b.bakimGecmisi.map(k => `
                <li>
                    <div class="bakim-ust">
                        <strong>${htmlKacis(k.tipEtiket)}</strong>
                        <span class="kart-alt">${tarihFormat(k.tarih)}</span>
                    </div>
                    ${k.aciklama ? `<p class="bakim-not">${htmlKacis(k.aciklama)}</p>` : ""}
                </li>
            `).join("");
        }

        document.getElementById("hizli-sula").addEventListener("click", async () => {
            const r = await fetch(`${API}/${id}/sula`, { method: "POST" });
            if (r.ok) {
                mesajGoster("Sulama kaydedildi.");
                yukle();
            }
        });

        document.getElementById("bitki-sil").addEventListener("click", async () => {
            if (!confirm("Bu bitkiyi silmek istediğine emin misin?")) return;
            const r = await fetch(`${API}/${id}`, { method: "DELETE" });
            if (r.ok) {
                window.location.href = "/";
            }
        });
    }

    document.getElementById("bakim-formu").addEventListener("submit", async e => {
        e.preventDefault();
        const istek = {
            tip: document.getElementById("bakim-tip").value,
            tarih: document.getElementById("bakim-tarih").value,
            aciklama: document.getElementById("bakim-aciklama").value
        };

        const r = await fetch(`${API}/${id}/bakim`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(istek)
        });

        if (r.ok) {
            document.getElementById("bakim-aciklama").value = "";
            mesajGoster("Bakım kaydı eklendi.");
            yukle();
        } else {
            mesajGoster("Bakım kaydı eklenemedi.", true);
        }
    });

    yukle();
}

async function sayfaFormBaslat() {
    const id = new URLSearchParams(window.location.search).get("id");
    document.getElementById("son-sulama").value = bugunIso();

    if (id) {
        document.getElementById("form-baslik").textContent = "Bitki Bilgilerini Düzenle";
        document.getElementById("kaydet-buton").textContent = "Değişiklikleri Kaydet";
        document.getElementById("geri-baglanti").href = `/detay.html?id=${id}`;
        document.getElementById("geri-baglanti").innerHTML = "&larr; Bitki detayına dön";
        document.getElementById("iptal-link").href = `/detay.html?id=${id}`;

        const yanit = await fetch(`${API}/${id}`);
        if (yanit.ok) {
            const b = await yanit.json();
            document.getElementById("ad").value = b.ad;
            document.getElementById("tur").value = b.tur;
            document.getElementById("kategori").value = b.kategori;
            document.getElementById("konum").value = b.konum;
            document.getElementById("sulama-araligi").value = b.sulamaAraligiGun;
            document.getElementById("isik").value = b.isikIhtiyaci;
            document.getElementById("son-sulama").value = b.sonSulamaTarihi;
            document.getElementById("notlar").value = b.notlar || "";
        }
    }

    document.getElementById("bitki-formu").addEventListener("submit", async e => {
        e.preventDefault();

        const veri = {
            ad: document.getElementById("ad").value.trim(),
            tur: document.getElementById("tur").value.trim(),
            kategori: document.getElementById("kategori").value,
            konum: document.getElementById("konum").value.trim(),
            sulamaAraligiGun: parseInt(document.getElementById("sulama-araligi").value, 10),
            isikIhtiyaci: document.getElementById("isik").value,
            sonSulamaTarihi: document.getElementById("son-sulama").value,
            notlar: document.getElementById("notlar").value.trim()
        };

        const url = id ? `${API}/${id}` : API;
        const method = id ? "PUT" : "POST";

        const r = await fetch(url, {
            method,
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(veri)
        });

        if (r.ok) {
            window.location.href = id ? `/detay.html?id=${id}` : "/";
        } else {
            mesajGoster("Kayıt sırasında hata oluştu. Bilgileri kontrol et.", true);
        }
    });
}
