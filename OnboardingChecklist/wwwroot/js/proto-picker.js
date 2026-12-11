// PROTO periode: the variant picker's keys and its sliding highlight. 1-4 and
// the arrows switch, R resets the period.
let pickOff;
export function pickerMove(nav) {
  // Without a nav: every picker on the page (the one inside an open dialog).
  for (const n of nav ? [nav] : document.querySelectorAll('.proto-picker')) {
    const el = n.querySelector('[data-active]'), hl = n.querySelector('.proto-picker-highlight');
    if (!el || !hl) continue;
    hl.style.width = el.offsetWidth + 'px';
    hl.style.transform = `translateX(${el.offsetLeft}px)`;
    requestAnimationFrame(() => requestAnimationFrame(() => n.setAttribute('data-ready', '')));
  }
}
export function picker(nav, ref, n) {
  pickOff?.abort();
  if (!nav && !n) return;
  pickOff = new AbortController();
  const signal = pickOff.signal;
  const count = n ?? nav.querySelectorAll('.proto-picker-item:not(.proto-picker-replay)').length;
  window.addEventListener('resize', () => pickerMove(nav), { signal });
  document.addEventListener('keydown', e => {
    const t = e.target;
    if ((t.tagName === 'INPUT' && !/^(checkbox|radio)$/.test(t.type)) || /^(TEXTAREA|SELECT)$/.test(t.tagName) || t.isContentEditable) return;
    if (e.metaKey || e.ctrlKey || e.altKey) return;
    const arrow = e.key === 'ArrowRight' ? 1 : e.key === 'ArrowLeft' ? -1 : 0;
    // The dividers use the arrows themselves, and so does a group of radios.
    if (arrow && (t.closest?.('[role="separator"]') || t.type === 'radio')) return;
    const num = parseInt(e.key, 10);
    if (num >= 1 && num <= count) ref.invokeMethodAsync('Go', num);
    else if (arrow) ref.invokeMethodAsync('Step', arrow);
    else if (e.key === 'r' || e.key === 'R') ref.invokeMethodAsync('Replay');
  }, { signal });
  pickerMove(nav);
}
