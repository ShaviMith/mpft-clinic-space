// Region → Site → Building dependent dropdowns, loaded from the location API
(function () {
    const region = document.getElementById('RegionId');
    const site = document.getElementById('SiteId');
    const building = document.getElementById('BuildingId');
    if (!region || !site || !building) return;

    function reset(select, placeholder) {
        select.innerHTML = '';
        select.add(new Option(placeholder, ''));
        select.disabled = true;
    }

    async function load(select, url, placeholder, selectedValue) {
        reset(select, 'Loading…');
        try {
            const response = await fetch(url, { headers: { 'Accept': 'application/json' } });
            if (!response.ok) throw new Error(`HTTP ${response.status}`);
            const items = await response.json();
            reset(select, placeholder);
            items.forEach(item =>
                select.add(new Option(item.name, item.id, false, String(item.id) === String(selectedValue))));
            select.disabled = false;
        } catch {
            reset(select, 'Could not load options – please refresh the page');
        }
    }

    region.addEventListener('change', async () => {
        reset(building, 'Select a site first');
        if (!region.value) { reset(site, 'Select a region first'); return; }
        await load(site, `/api/regions/${region.value}/sites`, 'Select a site');
    });

    site.addEventListener('change', async () => {
        if (!site.value) { reset(building, 'Select a site first'); return; }
        await load(building, `/api/sites/${site.value}/buildings`, 'Select a building');
    });

    // On page load. Also restores choices if the form came back with errors.
    (async () => {
        const r = region.dataset.selected, s = site.dataset.selected, b = building.dataset.selected;
        await load(region, '/api/regions', 'Select a region', r);
        if (r) await load(site, `/api/regions/${r}/sites`, 'Select a site', s);
        else reset(site, 'Select a region first');
        if (s) await load(building, `/api/sites/${s}/buildings`, 'Select a building', b);
        else reset(building, 'Select a site first');
    })();
})();