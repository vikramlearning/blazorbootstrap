if (!window.blazorBootstrap) {
    window.blazorBootstrap = {};
}

window.blazorBootstrap = {
    advancedFilter: {
        // .NET decides which panel is open and what it holds. The script shows the panel above everything else on the page, keeps it
        // inside the window, and handles the keys that must not wait for the server. Typed text and the active suggestion stay here,
        // so a slow connection never delays or reorders typing.
        initialize: (wrapperEl, dotNetHelper) => {
            if (!wrapperEl)
                return;

            window.blazorBootstrap.advancedFilter.dispose(wrapperEl);

            const controller = new AbortController();
            const options = { signal: controller.signal };
            // focusRequest: the last element .NET asked to focus, as "number:id". frame: the pending position update, or 0.
            // suggestTimer: the pending request for suggestions, or 0. activeIndex: the active suggestion, or -1. listText: the text the
            // active suggestion belongs to. wantsList: false once the user left the text box, emptied it, or pressed Escape, so suggestions
            // still on their way must not show. listEl: the list last seen. closingListEl: the list .NET was told to close, which stays here
            // until the answer arrives. commits: the committed texts not yet sent. mayHaveSelection: whether Backspace was sent to .NET since the last clear.
            const state = { controller, focusRequest: wrapperEl.dataset.bbFocus, frame: 0, observers: [], suggestTimer: 0, activeIndex: -1, listText: null, wantsList: false, listEl: null, closingListEl: null, commits: [], isCommitting: false, mayHaveSelection: false, backspaceStartedWithText: false };
            wrapperEl._bbAdvancedFilter = state;

            const boxEl = wrapperEl.querySelector('.bb-advanced-filter-box');
            const inputEl = wrapperEl.querySelector('.bb-advanced-filter-input');
            const getPanel = () => wrapperEl.querySelector(':scope > .bb-advanced-filter-panel');

            const invoke = async (method, ...args) => {
                let timer = 0;
                try {
                    // A call that is lost with a broken connection never returns, and typing must not wait for it forever.
                    const timeout = new Promise((_, reject) => timer = setTimeout(reject, 30000));
                    return await Promise.race([dotNetHelper.invokeMethodAsync(method, ...args), timeout]);
                } catch {
                    // The component was disposed or the circuit disconnected; app exceptions are raised in .NET.
                    return null;
                } finally {
                    clearTimeout(timer);
                }
            };

            const getList = () => wrapperEl.querySelector(':scope > .bb-advanced-filter-suggestions');

            // A new list can take the place of a closing one within one answer, so the element tells them apart.
            const isClosingList = () => !!state.closingListEl && state.closingListEl === getList();

            const getOptions = () => [...(getList()?.querySelectorAll('[role=option]') ?? [])];

            const setActive = (index) => {
                const items = getOptions();
                state.activeIndex = index >= 0 && index < items.length ? index : -1;
                items.forEach((item, k) => {
                    const isActive = k === state.activeIndex;
                    item.classList.toggle('active', isActive);
                    item.setAttribute('aria-selected', isActive ? 'true' : 'false');
                });
                if (state.activeIndex >= 0) {
                    inputEl.setAttribute('aria-activedescendant', items[state.activeIndex].id);
                    items[state.activeIndex].scrollIntoView({ block: 'nearest' });
                } else {
                    inputEl.removeAttribute('aria-activedescendant');
                }
            };

            // Closes the list alone: on a slow connection the user may have opened another panel by the time .NET gets the message. Until
            // the list is gone, the keys treat it as closed.
            const closeList = async () => {
                const listEl = getList();
                if (!listEl || isClosingList())
                    return;
                setActive(-1);
                state.closingListEl = listEl;
                await invoke('bbAdvancedFilterCloseSuggestions');
                if (state.closingListEl === listEl)
                    state.closingListEl = null;
            };

            // A list that arrives too late is never shown, and .NET closes it.
            const isUnwantedList = () => {
                const listEl = getList();
                if (!listEl || state.wantsList || (listEl.showPopover && listEl.matches(':popover-open')))
                    return false;
                closeList();
                return true;
            };

            // Places the panel under the box, or above it when there is more room, never outside the visible part of the window.
            const place = () => {
                const panelEl = getPanel();
                // Leaving the page removes the component before the script hears of it, and a removed panel cannot be shown.
                if (!panelEl?.isConnected || isUnwantedList())
                    return;

                // The browser's top layer: no scrolling area, stacking order, modal, or offcanvas can cut the panel off.
                if (panelEl.showPopover && !panelEl.matches(':popover-open'))
                    panelEl.showPopover();

                const gap = 4;
                const edge = 8;
                const rem = parseFloat(getComputedStyle(document.documentElement).fontSize) || 16;
                const box = boxEl.getBoundingClientRect();
                // The on-screen keyboard makes the visible part smaller than the window.
                const view = window.visualViewport;
                const viewTop = view?.offsetTop ?? 0;
                const viewLeft = view?.offsetLeft ?? 0;
                const viewWidth = Math.min(view?.width ?? Infinity, document.documentElement.clientWidth);
                const viewHeight = view?.height ?? window.innerHeight;

                // In a narrow place the panel is as wide as the box, and in a very narrow one as wide as its fields need.
                const wanted = Number(panelEl.dataset.bbWidth) * rem;
                // A little room to the window's sides, unless the box itself reaches them.
                const minLeft = Math.max(viewLeft, Math.min(viewLeft + edge, box.left));
                const maxRight = Math.min(viewLeft + viewWidth, Math.max(viewLeft + viewWidth - edge, box.right));
                const width = Math.min(Math.max(box.width < 30 * rem ? box.width : Math.min(wanted, box.width), 15 * rem), maxRight - minLeft);
                const anchor = (document.getElementById(panelEl.dataset.bbAnchor) ?? boxEl).getBoundingClientRect();
                const isEnd = panelEl.dataset.bbAlign === 'end';
                const isRtl = getComputedStyle(wrapperEl).direction === 'rtl';
                const wantedLeft = isEnd !== isRtl ? anchor.right - width : anchor.left;
                // Stay within the box first, then within the window.
                const left = Math.max(minLeft, Math.min(Math.max(box.left, Math.min(wantedLeft, box.right - width)), maxRight - width));

                const scrollTop = panelEl.scrollTop;
                panelEl.style.width = `${width}px`;
                panelEl.style.maxHeight = 'none';
                const height = panelEl.offsetHeight;
                const below = viewTop + viewHeight - edge - (box.bottom + gap);
                const above = box.top - gap - (viewTop + edge);
                const isAbove = height > below && above > below;
                const room = Math.min(Math.max(isAbove ? above : below, 10 * rem), viewHeight - 2 * edge);
                // A menu stays short enough to read; the builder takes the room it needs.
                const shown = Math.min(height, room, wanted > 40 * rem ? Infinity : 32 * rem);
                const wantedTop = isAbove ? box.top - gap - shown : box.bottom + gap;
                panelEl.style.maxHeight = `${shown}px`;
                panelEl.style.left = `${left}px`;
                panelEl.style.top = `${Math.max(viewTop + edge, Math.min(wantedTop, viewTop + viewHeight - edge - shown))}px`;
                panelEl.scrollTop = scrollTop;
            };

            const schedulePlace = () => {
                if (state.frame || !getPanel())
                    return;
                state.frame = requestAnimationFrame(() => {
                    state.frame = 0;
                    place();
                });
            };

            // Marks the first suggestion of a new list or text, because Enter takes it, and keeps the user's own choice otherwise.
            const updateActive = () => {
                const listEl = getList();
                const text = listEl?.dataset.bbText ?? null;
                if (text !== state.listText || listEl !== state.listEl) {
                    state.listText = text;
                    state.listEl = listEl;
                    setActive(text && !isClosingList() ? 0 : -1);
                } else if (text !== null) {
                    setActive(state.activeIndex);
                }
            };

            const suggest = (delay) => {
                clearTimeout(state.suggestTimer);
                state.wantsList = true;
                state.suggestTimer = setTimeout(() => {
                    state.suggestTimer = 0;
                    // A list for text typed after Enter could replace the panel that Enter is about to open.
                    if (!state.isCommitting)
                        invoke('bbAdvancedFilterSuggest', inputEl.value);
                }, delay);
            };

            const cancelSuggest = () => {
                clearTimeout(state.suggestTimer);
                state.suggestTimer = 0;
                state.wantsList = false;
            };

            // Sends the committed texts one at a time, because each can open a panel that the next typing belongs to: after "amount less"
            // and Enter the value box takes what was typed while it was on its way. Text that matches nothing comes back, unless the
            // user typed on.
            const sendCommits = async () => {
                if (state.isCommitting)
                    return;
                state.isCommitting = true;
                while (state.commits.length > 0) {
                    const { text, index } = state.commits.shift();
                    const isTaken = await invoke('bbAdvancedFilterCommit', text, index);
                    if (!isTaken) {
                        if (inputEl.value === '')
                            inputEl.value = text;
                        continue;
                    }
                    const valueEl = document.activeElement;
                    const panelEl = getPanel();
                    if (!panelEl?.contains(valueEl) || !valueEl.matches('input, textarea'))
                        continue;
                    const next = state.commits.shift();
                    const typed = next?.text ?? inputEl.value;
                    if (!typed)
                        continue;
                    if (!next)
                        inputEl.value = '';
                    valueEl.value = typed;
                    valueEl.dispatchEvent(new Event('input', { bubbles: true }));
                    if (next)
                        invoke('bbAdvancedFilterConfirm');
                }
                state.isCommitting = false;
                if (state.wantsList && document.activeElement === inputEl && inputEl.value.trim())
                    suggest(0);
            };

            // Empties the box at once. An active suggestion for an older text does not count: .NET then takes the first one for the
            // text that was typed. A click names the text of the list, because the user saw and chose exactly that suggestion.
            const commit = (index, listText) => {
                const text = listText ?? inputEl.value;
                const isCurrent = getList()?.dataset.bbText === text.trim();
                clearTimeout(state.suggestTimer);
                state.suggestTimer = 0;
                inputEl.value = '';
                // Text that matches nothing answers with a list that says so.
                state.wantsList = true;
                state.commits.push({ text, index: isCurrent ? index : -1 });
                sendCommits();
            };

            const clearSelection = () => {
                if (!state.mayHaveSelection)
                    return;
                state.mayHaveSelection = false;
                invoke('bbAdvancedFilterClearSelection');
            };

            // .NET names the element to focus in an attribute, so it is focused as soon as the change is on the page, without another
            // round trip. The panel is shown first, because a hidden element cannot take focus.
            const onChanged = () => {
                place();
                updateActive();
                const request = wrapperEl.dataset.bbFocus;
                if (request === state.focusRequest)
                    return;
                state.focusRequest = request;
                const element = document.getElementById(request?.slice(request.indexOf(':') + 1));
                const panelEl = getPanel();
                element?.focus({ preventScroll: !!panelEl?.contains(element) });
                if (panelEl?.contains(element))
                    element.scrollIntoView({ block: 'nearest' });
            };

            const mutations = new MutationObserver(onChanged);
            mutations.observe(wrapperEl, { attributes: true, attributeFilter: ['data-bb-focus', 'data-bb-text'], childList: true, subtree: true });
            const sizes = new ResizeObserver(schedulePlace);
            sizes.observe(boxEl);
            state.observers.push(mutations, sizes);

            window.addEventListener('resize', schedulePlace, options);
            window.addEventListener('scroll', schedulePlace, { ...options, capture: true, passive: true });
            window.visualViewport?.addEventListener('resize', schedulePlace, options);
            window.visualViewport?.addEventListener('scroll', schedulePlace, options);

            document.addEventListener('pointerdown', (e) => {
                if (getPanel() && !wrapperEl.contains(e.target))
                    invoke('bbAdvancedFilterClose', false);
            }, { ...options, capture: true });

            // Tab out of the component closes the panel, and out of the text box the suggestions. Switching windows does not.
            wrapperEl.addEventListener('focusout', (e) => {
                if (e.target === inputEl) {
                    clearSelection();
                    if (e.relatedTarget || document.activeElement !== inputEl)
                        cancelSuggest();
                }
                if (!e.relatedTarget)
                    return;
                const isLeaving = !wrapperEl.contains(e.relatedTarget);
                if (isLeaving || e.target === inputEl)
                    closeList();
                if (isLeaving && getPanel() && !getList())
                    invoke('bbAdvancedFilterClose', false);
            }, options);

            const onTextChanged = () => {
                if (inputEl.value.trim()) {
                    suggest(150);
                } else {
                    cancelSuggest();
                    closeList();
                }
            };

            inputEl.addEventListener('input', (e) => {
                clearSelection();
                if (!e.isComposing)
                    onTextChanged();
            }, options);

            inputEl.addEventListener('compositionend', onTextChanged, options);

            inputEl.addEventListener('keydown', (e) => {
                // Enter that confirms an IME composition never adds a filter (keyCode 229 covers Safari).
                if (e.isComposing || (e.keyCode === 229 && e.key === 'Enter'))
                    return;

                if (e.key === 'ArrowDown' || e.key === 'ArrowUp') {
                    e.preventDefault();
                    const count = isClosingList() ? 0 : getOptions().length;
                    if (count === 0) {
                        suggest(0);
                        return;
                    }
                    const step = e.key === 'ArrowDown' ? 1 : -1;
                    setActive(state.activeIndex < 0 ? (step > 0 ? 0 : count - 1) : (state.activeIndex + step + count) % count);
                }
                else if (e.key === 'Enter') {
                    const isEmpty = !inputEl.value.trim();
                    // A second Enter, pressed before the answer to the first one.
                    if (isEmpty && state.isCommitting) {
                        e.preventDefault();
                        return;
                    }
                    if (isEmpty && state.activeIndex < 0)
                        return; // an empty box lets Enter submit a form around the component
                    e.preventDefault();
                    commit(state.activeIndex);
                }
                else if (e.key === 'Backspace') {
                    if (!e.repeat)
                        state.backspaceStartedWithText = inputEl.value !== '';
                    // Only a fresh press in a box that was already empty touches a token; holding Backspace never does.
                    if (e.repeat || state.backspaceStartedWithText || inputEl.value !== '')
                        return;
                    cancelSuggest();
                    state.mayHaveSelection = true;
                    invoke('bbAdvancedFilterSelectOrRemoveLastToken');
                }
                else if (e.key === 'Escape') {
                    clearSelection();
                    cancelSuggest();
                }
            }, options);

            // A click on the box's empty area or on the text box lists the suggestions; a click on a suggestion keeps focus in the box.
            boxEl.addEventListener('click', (e) => {
                if (inputEl.disabled || e.target.closest('button'))
                    return;
                inputEl.focus();
                state.wantsList = true;
                if (!getList() || isClosingList())
                    suggest(0);
            }, options);

            wrapperEl.addEventListener('mousedown', (e) => {
                if (getList()?.contains(e.target))
                    e.preventDefault();
            }, options);

            wrapperEl.addEventListener('click', (e) => {
                const item = e.target.closest('[role=option]');
                // The second click of a double-click finds the same list on a slow connection.
                if (item && !state.isCommitting && getList()?.contains(item))
                    commit(getOptions().indexOf(item), getList().dataset.bbText);
            }, options);

            wrapperEl.addEventListener('keydown', (e) => {
                const panelEl = getPanel();
                // Keys that belong to an IME composition are not commands (keyCode 229 covers Safari's Enter).
                if (!panelEl || e.isComposing || (e.keyCode === 229 && e.key === 'Enter'))
                    return;

                if (e.key === 'Escape') {
                    // Escape closes the panel only, not a surrounding modal or offcanvas.
                    e.preventDefault();
                    e.stopPropagation();
                    if (getList())
                        closeList();
                    else
                        invoke('bbAdvancedFilterClose', true);
                    return;
                }

                if (!panelEl.contains(e.target))
                    return;

                const isSearch = e.target.matches('[data-bb-field-search]');

                if (e.key === 'Enter' && e.target.matches('input')) {
                    // Enter confirms the panel, never a form around the component. It goes to .NET after what was typed, so it counts
                    // even while the button is still disabled here on a slow connection.
                    e.preventDefault();
                    if (isSearch)
                        invoke('bbAdvancedFilterChooseFirstField', e.target.value);
                    else
                        invoke('bbAdvancedFilterConfirm');
                    return;
                }

                const step = { ArrowDown: 1, ArrowUp: -1, Home: 0, End: 0 }[e.key];
                if (step === undefined || !(isSearch ? step : e.target.matches('.dropdown-item')))
                    return;
                const items = [...panelEl.querySelectorAll('.dropdown-item:enabled')];
                if (items.length === 0)
                    return;
                e.preventDefault();
                const index = items.indexOf(e.target);
                const next = e.key === 'Home' || (isSearch && step > 0) ? 0 : e.key === 'End' || (isSearch && step < 0) ? items.length - 1 : (index + step + items.length) % items.length;
                items[next].focus();
            }, options);

            onChanged();
        },
        dispose: (wrapperEl) => {
            const state = wrapperEl?._bbAdvancedFilter;
            if (!state)
                return;
            state.controller.abort();
            state.observers.forEach(observer => observer.disconnect());
            cancelAnimationFrame(state.frame);
            clearTimeout(state.suggestTimer);
            delete wrapperEl._bbAdvancedFilter;
        }
    },
    de: {
        DELETE: 46,
        BACKSPACE: 8,
        TAB: 9,
        ENTER: 13,
        ESCAPE: 27,
        ARROWLEFT: 37,
        ARROWUP: 38,
        ARROWRIGHT: 39,
        ARROWDOWN: 40,
        SPACE: 32,
        END: 35,
        HOME: 36,
        PAGE_UP: 33,
        PAGE_DOWN: 34,
        PAGEUP: 33,
        PAGEDOWN: 34
    },
    fe: {
        DELETE: "Delete",
        BACKSPACE: "Backspace",
        TAB: "Tab",
        ENTER: "Enter",
        ESC: "Escape",
        ARROWLEFT: "ArrowLeft",
        ARROWUP: "ArrowUp",
        ARROWRIGHT: "ArrowRight",
        ARROWDOWN: "ArrowDown",
        SPACE: "Space",
        END: "End",
        HOME: "Home",
        PAGE_UP: "PageUp",
        PAGE_DOWN: "PageDown"
    },
    ge: {
        CTRL: "CTRL",
        ALT: "ALT",
        SHIFT: "SHIFT"
    },
    alert: {
        initialize: (elementId, dotNetHelper) => {
            let alertEl = document.getElementById(elementId);
            if (alertEl == null)
                return;

            alertEl.addEventListener('close.bs.alert', function () {
                dotNetHelper.invokeMethodAsync('bsCloseAlert');
            });
            alertEl.addEventListener('closed.bs.alert', function () {
                dotNetHelper.invokeMethodAsync('bsClosedAlert');
            });

            bootstrap?.Alert?.getOrCreateInstance(alertEl);
        },
        close: (elementId) => {
            let alertEl = document.getElementById(elementId);
            if (alertEl != null)
                bootstrap?.Alert?.getOrCreateInstance(alertEl)?.close();
        },
        dispose: (elementId) => {
            let alertEl = document.getElementById(elementId);
            if (alertEl != null)
                bootstrap?.Alert?.getOrCreateInstance(alertEl)?.dispose();
        }
    },
    autocomplete: {
        initialize: (elementRef, dotNetHelper) => {
            let dropdownToggleEl = elementRef;
            if (dropdownToggleEl == null)
                return;

            dropdownToggleEl.addEventListener('show.bs.dropdown', function () {
                dotNetHelper.invokeMethodAsync('bsShowAutocomplete');
            });
            dropdownToggleEl.addEventListener('shown.bs.dropdown', function () {
                dotNetHelper.invokeMethodAsync('bsShownAutocomplete');
            });
            dropdownToggleEl.addEventListener('hide.bs.dropdown', function () {
                dotNetHelper.invokeMethodAsync('bsHideAutocomplete');
            });
            dropdownToggleEl.addEventListener('hidden.bs.dropdown', function () {
                dotNetHelper.invokeMethodAsync('bsHiddenAutocomplete');
            });

            bootstrap?.Dropdown?.getOrCreateInstance(elementRef);
        },
        show: (elementRef) => {
            if (elementRef != null)
                bootstrap?.Dropdown?.getOrCreateInstance(elementRef)?.show();
        },
        hide: (elementRef) => {
            if (elementRef != null)
                bootstrap?.Dropdown?.getOrCreateInstance(elementRef)?.hide();
        },
        dispose: (elementRef) => {
            if (elementRef != null)
                bootstrap?.Dropdown?.getOrCreateInstance(elementRef)?.dispose();
        },
        focusListItem: (ul, key, startIndex) => {
            if (!ul || startIndex < -1) return;

            let childNodes = ul.getElementsByTagName('LI');

            if (!childNodes || childNodes.length === 0) return;

            if (startIndex === undefined || startIndex === null)
                startIndex = -1;

            let nextSelectedIndex = startIndex;

            if (key === window.blazorBootstrap.fe.ARROWDOWN) {
                if (nextSelectedIndex < childNodes.length - 1)
                    nextSelectedIndex++;
            }
            else if (key === window.blazorBootstrap.fe.ARROWUP) {
                if (nextSelectedIndex > 0 && nextSelectedIndex <= childNodes.length - 1)
                    nextSelectedIndex--;
            }
            else if (key === window.blazorBootstrap.fe.HOME) {
                nextSelectedIndex = 0;
            }
            else if (key === window.blazorBootstrap.fe.END) {
                nextSelectedIndex = childNodes.length - 1;
            }
            else
                return;

            // reset li element focus
            let highlighted = ul.querySelectorAll('.dropdown-item-highlight');
            if (highlighted.length) {
                for (let i = 0; i < highlighted.length; i++) {
                    highlighted[i].classList.remove('dropdown-item-highlight');
                }
            }

            // focus on the next li element
            if (nextSelectedIndex >= 0 && nextSelectedIndex <= childNodes.length - 1) {
                childNodes[nextSelectedIndex].classList.add('dropdown-item-highlight');
                ul.scrollTop = childNodes[nextSelectedIndex].offsetTop;
            }

            return nextSelectedIndex;
        }
    },
    collapse: {
        initialize: (elementId, parent, toggle, dotNetHelper) => {
            let collapseEl = document.getElementById(elementId);
            if (collapseEl == null)
                return;

            collapseEl.addEventListener('show.bs.collapse', (event) => {
                dotNetHelper.invokeMethodAsync('bsShowCollapse');
            });
            collapseEl.addEventListener('shown.bs.collapse', (event) => {
                dotNetHelper.invokeMethodAsync('bsShownCollapse');
            });
            collapseEl.addEventListener('hide.bs.collapse', (event) => {
                dotNetHelper.invokeMethodAsync('bsHideCollapse');
            });
            collapseEl.addEventListener('hidden.bs.collapse', (event) => {
                dotNetHelper.invokeMethodAsync('bsHiddenCollapse');
            });

            let options = { parent: parent, toggle: toggle };
            bootstrap?.Collapse?.getOrCreateInstance(collapseEl, options);
        },
        show: (elementId) => {
            let collapseEl = document.getElementById(elementId);
            if (collapseEl != null)
                bootstrap?.Collapse?.getOrCreateInstance(collapseEl)?.show();
        },
        hide: (elementId) => {
            let collapseEl = document.getElementById(elementId);
            if (collapseEl != null)
                bootstrap?.Collapse?.getOrCreateInstance(collapseEl)?.hide();
        },
        toggle: (elementId) => {
            let collapseEl = document.getElementById(elementId);
            if (collapseEl != null)
                bootstrap?.Collapse?.getOrCreateInstance(collapseEl)?.toggle();
        },
        dispose: (elementId) => {
            let collapseEl = document.getElementById(elementId);
            if (collapseEl != null)
                bootstrap?.Collapse?.getOrCreateInstance(collapseEl)?.dispose();
        }
    },
    confirmDialog: {
        show: (elementId) => {
            let confirmDialogEl = document.getElementById(elementId);
            if (confirmDialogEl != null) {
                // Open from now on for the page release (modal.releasePage); the 'show' class follows after the delay.
                confirmDialogEl.setAttribute('data-bb-open', '');
                // When it opened, on the same clock as event time stamps, for modal.topOpenOverlay.
                confirmDialogEl.bbOpenedAt = performance.now();
                setTimeout(() => confirmDialogEl.classList.add('show'), 90); // added delay for server
            }

            let bodyEl = document.getElementsByTagName('body');
            if (bodyEl.length > 0) {
                // The page's own overflow, so a Modal or Offcanvas opened over this dialog restores it, not this lock.
                let overflow = bodyEl[0].style['overflow'];
                if (overflow !== 'hidden')
                    window.blazorBootstrap.confirmDialog.pageOverflow = overflow;
                bodyEl[0].style['overflow'] = 'hidden';
            }
        },
        pageOverflow: null,
        hide: (elementId) => {
            let confirmDialogEl = document.getElementById(elementId);
            if (confirmDialogEl != null) {
                confirmDialogEl.classList.remove('show');
                confirmDialogEl.removeAttribute('data-bb-open');
            }

            // Put back the page's own overflow, unless another ConfirmDialog, Modal or Offcanvas still locks the page
            // (that one restores it when it closes). With no saved value, the page was already locked before this dialog.
            let modal = window.blazorBootstrap.modal;
            modal.pruneOverlays();
            // Include one the listeners never saw open (opened by code that stopped its 'show' event).
            modal.trackOpenOverlays(null);
            let isPageStillLocked = modal.isConfirmDialogOpen() || [...modal.openOverlays].some(modal.locksPage);
            let pageOverflow = window.blazorBootstrap.confirmDialog.pageOverflow;
            if (!isPageStillLocked && pageOverflow != null) {
                if (pageOverflow)
                    document.body.style.setProperty('overflow', pageOverflow);
                else
                    document.body.style.removeProperty('overflow');
            }
            // A Modal or Offcanvas opened over this dialog saved the dialog's lock as the page's own overflow, so it
            // would leave the page locked when it closes. Give it the page's own value instead. With two or more opened
            // over it, the last one saved the one below's lock, which must stay until that one closes too.
            if (isPageStillLocked && pageOverflow != null && !modal.isConfirmDialogOpen()
                && [...modal.openOverlays].filter(modal.locksPage).length === 1
                && document.body.getAttribute('data-bs-overflow') === 'hidden') {
                if (pageOverflow)
                    document.body.setAttribute('data-bs-overflow', pageOverflow);
                else
                    document.body.removeAttribute('data-bs-overflow');
            }
            if (!modal.isConfirmDialogOpen())
                window.blazorBootstrap.confirmDialog.pageOverflow = null;

            // Finish releasing the page if a Modal or Offcanvas was removed while open behind this dialog
            // (the dialog's own backdrop kept the release waiting).
            setTimeout(() => window.blazorBootstrap.modal.releasePage(), 0);
        }
    },
    calendar: {
        // Pixels a mouse must move before a press becomes a drag, so a plain click stays a click.
        dragThreshold: 4,
        // Pixels from an event's edge that resize it instead of moving it.
        edgeSize: 6,
        // Milliseconds a finger must rest before a touch becomes a drag; moving sooner scrolls the page instead.
        holdDelay: 500,
        instances: {},
        // Bootstrap events that tell a hidden container has been shown. They bubble to the document.
        shownEvents: ['shown.bs.tab', 'shown.bs.modal', 'shown.bs.offcanvas', 'shown.bs.collapse'],
        addDays: (dateText, days) => {
            let parts = dateText.split('-');
            let date = new Date(parseInt(parts[0]), parseInt(parts[1]) - 1, parseInt(parts[2]) + days);

            return window.blazorBootstrap.calendar.formatDate(date);
        },
        cancelDrag: (instance) => {
            let drag = instance.drag;
            if (!drag)
                return;

            // The press that was dragging still ends in a click; that click must not select a day or open an event.
            if (drag.active)
                instance.suppressClickUntil = Date.now() + 60000;

            window.blazorBootstrap.calendar.endDrag(instance);
        },
        clearPreview: (instance) => {
            if (instance.highlighted) {
                instance.highlighted.forEach(el => el.classList.remove('bb-calendar-drop-target'));
                instance.highlighted = null;
            }

            if (instance.previewEl) {
                instance.previewEl.remove();
                instance.previewEl = null;
            }
        },
        dayDifference: (fromText, toText) => {
            let from = fromText.split('-');
            let to = toText.split('-');

            return Math.round((Date.UTC(parseInt(to[0]), parseInt(to[1]) - 1, parseInt(to[2])) - Date.UTC(parseInt(from[0]), parseInt(from[1]) - 1, parseInt(from[2]))) / 86400000);
        },
        dispose: (elementId) => {
            let instance = window.blazorBootstrap.calendar.instances[elementId];
            if (!instance)
                return;

            window.blazorBootstrap.calendar.endDrag(instance);
            clearInterval(instance.timer);
            instance.resizeObserver?.disconnect();

            if (instance.root) {
                instance.root.removeEventListener('pointerdown', instance.onPointerDown);
                instance.root.removeEventListener('pointermove', instance.onPointerMove);
                instance.root.removeEventListener('pointerup', instance.onPointerUp);
                instance.root.removeEventListener('pointercancel', instance.onPointerCancel);
                instance.root.removeEventListener('click', instance.onClickCapture, true);
                instance.root.removeEventListener('touchmove', instance.onTouchMove);
                instance.root.removeEventListener('contextmenu', instance.onContextMenu);
                instance.root.removeEventListener('keydown', instance.onGridKeyDown);
            }

            document.removeEventListener('keydown', instance.onKeyDown, true);
            window.blazorBootstrap.calendar.shownEvents.forEach(name => document.removeEventListener(name, instance.onContainerShown));
            delete window.blazorBootstrap.calendar.instances[elementId];
        },
        endDrag: (instance) => {
            let drag = instance.drag;
            if (!drag)
                return;

            clearTimeout(drag.holdTimer);
            window.blazorBootstrap.calendar.clearPreview(instance);
            drag.eventEl?.classList.remove('bb-calendar-event-dragging');

            if (instance.root) {
                instance.root.classList.remove('bb-calendar-dragging');

                try {
                    instance.root.releasePointerCapture(drag.pointerId);
                } catch {
                    // The pointer was not captured, or is already gone.
                }
            }

            instance.drag = null;
        },
        finishDrag: (instance) => {
            let drag = instance.drag;
            if (!drag)
                return;

            let result = drag.active ? drag.result : null;
            let wasActive = drag.active;

            window.blazorBootstrap.calendar.endDrag(instance);

            if (!wasActive)
                return;

            // The press that was dragging still ends in a click; that click must not select a day or open an event.
            instance.suppressClickUntil = Date.now() + 400;

            if (!result || !instance.dotNetHelper)
                return;

            // The calendar never changes an event itself: it reports what the user did, and the app applies or ignores it.
            // The event's times as read when the drag started go with its key, so .NET can tell whether the key still means that event.
            let call = drag.mode === 'select'
                ? instance.dotNetHelper.invokeMethodAsync('OnRangeSelectedJS', result.start, result.end, result.allDay)
                : drag.mode === 'move'
                    ? instance.dotNetHelper.invokeMethodAsync('OnEventMovedJS', drag.key, drag.start, drag.end, result.start)
                    : instance.dotNetHelper.invokeMethodAsync('OnEventResizedJS', drag.key, drag.start, drag.end, result.start, result.end);

            call.catch(() => { });
        },
        focusIn: (elementId, selector) => {
            // Moves keyboard focus into a part of the calendar that has just opened or closed, such as the jump-to-date picker.
            let target = document.getElementById(elementId)?.querySelector(selector);

            if (target != null && typeof target.focus === 'function')
                target.focus();
        },
        formatDate: (date) =>
            `${String(date.getFullYear()).padStart(4, '0')}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`,
        formatDateTime: (dateText, minutes) => {
            // Minutes may reach or pass 24 hours (an end at midnight); the date moves on with them.
            let date = window.blazorBootstrap.calendar.addDays(dateText, Math.floor(minutes / 1440));
            let rest = ((minutes % 1440) + 1440) % 1440;

            return `${date}T${String(Math.floor(rest / 60)).padStart(2, '0')}:${String(rest % 60).padStart(2, '0')}:00`;
        },
        getEventDragMode: (instance, eventEl, isBlock, event) => {
            let options = instance.options;
            let edge = window.blazorBootstrap.calendar.edgeSize;
            let rect = eventEl.getBoundingClientRect();

            if (options.allowEventResize) {
                if (isBlock) {
                    if (event.clientY - rect.top <= edge) return 'resize-start';
                    if (rect.bottom - event.clientY <= edge) return 'resize-end';
                } else if (eventEl.dataset.bbBar === 'true') {
                    // The start edge is on the left, or on the right in a right-to-left page.
                    // An edge that continues in another week row is not an end of the event, so it does not resize.
                    let isRtl = getComputedStyle(eventEl).direction === 'rtl';
                    let atLeft = event.clientX - rect.left <= edge;
                    let atRight = rect.right - event.clientX <= edge;

                    if ((isRtl ? atRight : atLeft) && !eventEl.classList.contains('bb-calendar-event-continues-before')) return 'resize-start';
                    if ((isRtl ? atLeft : atRight) && !eventEl.classList.contains('bb-calendar-event-continues-after')) return 'resize-end';
                }
            }

            return options.allowEventMove ? 'move' : null;
        },
        getResult: (instance, drag, target) => {
            let calendar = window.blazorBootstrap.calendar;
            let slot = instance.options.slotMinutes;

            if (drag.mode === 'select') {
                if (drag.origin.kind === 'day') {
                    if (!target || target.kind !== 'day')
                        return null;

                    // Dragging backward gives the same range as dragging forward.
                    let first = drag.origin.date < target.date ? drag.origin.date : target.date;
                    let last = drag.origin.date < target.date ? target.date : drag.origin.date;

                    return { allDay: true, firstDay: first, lastDay: last, start: `${first}T00:00:00`, end: `${calendar.addDays(last, 1)}T00:00:00` };
                }

                if (!target || target.kind !== 'slot')
                    return null;

                let from = Math.min(drag.origin.minutes, target.minutes);
                let to = Math.max(drag.origin.minutes, target.minutes) + slot;

                return { allDay: false, column: drag.origin.column, fromMinutes: from, toMinutes: to, start: calendar.formatDateTime(drag.origin.date, from), end: calendar.formatDateTime(drag.origin.date, to) };
            }

            if (!drag.isBlock) {
                // An event drawn across days moves and resizes by whole days and keeps its times of day.
                if (!target || target.kind !== 'day' || drag.origin.kind !== 'day')
                    return null;

                // The pointer is still on the day it started on: nothing has changed, wherever the event's own ends are.
                if (target.date === drag.origin.date)
                    return null;

                let firstDay = drag.firstDay;
                let lastDay = drag.lastDay;
                let startShift = 0;
                let endShift = 0;

                if (drag.mode === 'move') {
                    startShift = endShift = calendar.dayDifference(drag.origin.date, target.date);
                } else if (drag.mode === 'resize-start') {
                    startShift = calendar.dayDifference(firstDay, target.date > lastDay ? lastDay : target.date);
                } else {
                    endShift = calendar.dayDifference(lastDay, target.date < firstDay ? firstDay : target.date);
                }

                if (startShift === 0 && endShift === 0)
                    return null;

                return {
                    allDay: true,
                    firstDay: calendar.addDays(firstDay, startShift),
                    lastDay: calendar.addDays(lastDay, endShift),
                    start: calendar.shiftDateTime(drag.start, startShift),
                    end: calendar.shiftDateTime(drag.end, endShift)
                };
            }

            // A timed event in a day column moves and resizes by whole slots.
            if (!target || target.kind !== 'slot')
                return null;

            // The pointer is still in the slot it started in: nothing has changed, even for an event that does not
            // start or end on a slot. Without this a click with a small wobble would snap such an event to the slot.
            if (drag.origin.kind === 'slot' && target.minutes === drag.origin.minutes && (drag.mode !== 'move' || target.date === drag.origin.date))
                return null;

            let startMinutes = calendar.minutesOfDay(drag.start);
            let endMinutes = drag.end.substring(0, 10) > drag.start.substring(0, 10) ? 1440 : calendar.minutesOfDay(drag.end);
            let date = drag.start.substring(0, 10);

            if (drag.mode === 'move') {
                // The slot the user grabbed stays under the pointer.
                let grabbedSlot = drag.origin.kind === 'slot' ? drag.origin.minutes : startMinutes - startMinutes % slot;
                let newStart = Math.max(instance.options.dayStart, target.minutes - (grabbedSlot - (startMinutes - startMinutes % slot)));
                let length = Math.max(slot, endMinutes - startMinutes);

                if (target.date === date && newStart === startMinutes)
                    return null;

                return { allDay: false, column: target.column, fromMinutes: newStart, toMinutes: newStart + length, start: calendar.formatDateTime(target.date, newStart), end: calendar.formatDateTime(target.date, newStart + length) };
            }

            if (drag.mode === 'resize-start') {
                let newStart = Math.min(target.minutes, endMinutes - slot);

                if (newStart === startMinutes)
                    return null;

                return { allDay: false, column: drag.column, fromMinutes: newStart, toMinutes: endMinutes, start: calendar.formatDateTime(date, newStart), end: drag.end };
            }

            let newEnd = Math.max(target.minutes + slot, startMinutes - startMinutes % slot + slot);

            if (newEnd === endMinutes)
                return null;

            return { allDay: false, column: drag.column, fromMinutes: startMinutes, toMinutes: newEnd, start: drag.start, end: calendar.formatDateTime(date, newEnd) };
        },
        hitTest: (root, x, y, column) => {
            // Inside one day column (a selection or a resize stays in its column), the slot is found by height alone,
            // so the pointer may wander sideways.
            if (column) {
                let slots = [...column.querySelectorAll('.bb-calendar-slot')];
                if (slots.length === 0)
                    return null;

                let slotEl = slots.find(el => y < el.getBoundingClientRect().bottom) ?? slots[slots.length - 1];

                return { kind: 'slot', date: column.dataset.bbDate, minutes: parseInt(slotEl.dataset.bbMinutes), column: column };
            }

            // Events lie on top of the cells, so every element under the point is checked, not only the top one.
            for (let el of document.elementsFromPoint(x, y)) {
                if (!root.contains(el))
                    continue;

                if (el.classList.contains('bb-calendar-slot'))
                    return { kind: 'slot', date: el.parentElement.dataset.bbDate, minutes: parseInt(el.dataset.bbMinutes), column: el.parentElement };

                if (el.classList.contains('bb-calendar-day') || el.classList.contains('bb-calendar-allday-cell'))
                    return { kind: 'day', date: el.dataset.bbDate };
            }

            return null;
        },
        initialize: (elementId, dotNetHelper, options) => {
            let calendar = window.blazorBootstrap.calendar;

            calendar.dispose(elementId);

            let root = document.getElementById(elementId);
            let instance = {
                clockDate: null, dotNetHelper: dotNetHelper, drag: null, elementId: elementId, highlighted: null, options: null,
                pendingScrollMinutes: null, previewEl: null, resizeObserver: null, root: root, scrollAttempts: 0, scrollKey: null,
                suppressClickUntil: 0, timer: null
            };

            instance.onPointerDown = (event) => calendar.onPointerDown(instance, event);
            instance.onPointerMove = (event) => calendar.onPointerMove(instance, event);
            instance.onPointerUp = (event) => {
                if (instance.drag && event.pointerId === instance.drag.pointerId)
                    calendar.finishDrag(instance);
            };
            instance.onPointerCancel = (event) => {
                if (instance.drag && event.pointerId === instance.drag.pointerId)
                    calendar.endDrag(instance);
            };
            instance.onClickCapture = (event) => {
                if (Date.now() >= instance.suppressClickUntil)
                    return;

                instance.suppressClickUntil = 0;
                event.stopPropagation();
                event.preventDefault();
            };
            // Escape belongs to the calendar while it has a drag to cancel or a popup to close. The listener runs in the
            // capture phase and stops the key there, so a modal or an offcanvas that holds the calendar does not close too.
            instance.onKeyDown = (event) => {
                if (event.key !== 'Escape')
                    return;

                if (instance.drag && instance.drag.active) {
                    event.stopPropagation();
                    event.preventDefault();
                    calendar.cancelDrag(instance);

                    return;
                }

                if (root == null || !(event.target instanceof Node) || !root.contains(event.target))
                    return;

                let closeButton = root.querySelector('.bb-calendar-more-list .btn-close');
                let titleEl = root.querySelector('.bb-calendar-date-popup') == null ? null : root.querySelector('.bb-calendar-title');

                if (closeButton == null && titleEl == null)
                    return;

                event.stopPropagation();
                event.preventDefault();

                // The day list's close button closes it and returns focus to "+N more". The title closes the picker it opened.
                if (closeButton != null) {
                    closeButton.click();
                } else {
                    titleEl.click();
                    titleEl.focus();
                }
            };
            instance.onGridKeyDown = (event) => calendar.onGridKeyDown(instance, event);
            // A tab, modal, offcanvas, or collapse that holds the calendar has just been shown: the calendar now has a size to scroll in.
            instance.onContainerShown = () => calendar.retryScroll(instance);
            // Once a touch drag has begun, the finger moves the selection or the event, not the page.
            instance.onTouchMove = (event) => {
                if (instance.drag && instance.drag.active)
                    event.preventDefault();
            };
            // A long press must start a drag, not open the browser's menu.
            instance.onContextMenu = (event) => {
                if (instance.drag && instance.drag.touch)
                    event.preventDefault();
            };

            if (root != null) {
                root.addEventListener('pointerdown', instance.onPointerDown);
                root.addEventListener('pointermove', instance.onPointerMove);
                root.addEventListener('pointerup', instance.onPointerUp);
                root.addEventListener('pointercancel', instance.onPointerCancel);
                root.addEventListener('click', instance.onClickCapture, true);
                root.addEventListener('touchmove', instance.onTouchMove, { passive: false });
                root.addEventListener('contextmenu', instance.onContextMenu);
                root.addEventListener('keydown', instance.onGridKeyDown);

                // A calendar that starts hidden, for example in an inactive tab or a closed modal, has no size to scroll in.
                // The scroll waits until the calendar gets a size.
                if (typeof ResizeObserver !== 'undefined') {
                    instance.resizeObserver = new ResizeObserver(() => calendar.retryScroll(instance));
                    instance.resizeObserver.observe(root);
                }
            }

            document.addEventListener('keydown', instance.onKeyDown, true);
            calendar.shownEvents.forEach(name => document.addEventListener(name, instance.onContainerShown));

            // The current-time line follows the clock; a check every half minute keeps it within a minute of the time.
            // The same check tells .NET when the day has changed, so "today" moves on.
            instance.timer = setInterval(() => {
                calendar.updateNowLine(instance);
                calendar.retryScroll(instance);

                if (calendar.formatDate(new Date()) !== instance.clockDate)
                    calendar.reportClock(instance);
            }, 30000);
            calendar.instances[elementId] = instance;
            calendar.update(elementId, options);
            calendar.reportClock(instance);
        },
        millisecondsOfDay: () => {
            let now = new Date();

            return ((now.getHours() * 60 + now.getMinutes()) * 60 + now.getSeconds()) * 1000 + now.getMilliseconds();
        },
        minutesOfDay: (dateTimeText) => parseInt(dateTimeText.substring(11, 13)) * 60 + parseInt(dateTimeText.substring(14, 16)),
        navigate: (instance, direction) => {
            let root = instance.root;
            let button = root.querySelector(`.bb-calendar-toolbar [data-bb-nav="${direction}"]`);
            if (button == null)
                return;

            button.click();

            // The new period can have fewer cells; if the focused one is gone, focus goes to the cell the Tab key stops at.
            let restoreFocus = () => {
                if (window.blazorBootstrap.calendar.instances[instance.elementId] === instance && !root.contains(document.activeElement))
                    root.querySelector('.bb-calendar-body [tabindex="0"]')?.focus();
            };

            setTimeout(restoreFocus, 200);
            setTimeout(restoreFocus, 800);
        },
        onGridKeyDown: (instance, event) => {
            let calendar = window.blazorBootstrap.calendar;
            let root = instance.root;
            let el = event.target;

            if (root == null || !(el instanceof Element) || event.altKey || event.ctrlKey || event.metaKey || event.shiftKey)
                return;

            // Only the cells themselves are handled here: a day, an all-day cell, a time slot, or a day of the jump-to-date picker.
            // Buttons inside the calendar (events, the toolbar) keep the browser's own keys.
            let isDay = el.classList.contains('bb-calendar-day');
            let isAllDay = el.classList.contains('bb-calendar-allday-cell');
            let isSlot = el.classList.contains('bb-calendar-slot');
            let isPickerDay = el.dataset.bbDate != null && el.parentElement != null && el.parentElement.classList.contains('bb-calendar-date-picker-grid');

            if (!isDay && !isAllDay && !isSlot && !isPickerDay)
                return;

            let key = event.key;

            if (key === 'Enter' || key === ' ') {
                // A picker day is a button, which the browser activates itself. The other cells do what a click does.
                if (isPickerDay)
                    return;

                event.preventDefault();
                el.click();

                return;
            }

            if ((key === 'PageUp' || key === 'PageDown') && !isPickerDay) {
                event.preventDefault();
                calendar.navigate(instance, key === 'PageDown' ? 'next' : 'previous');

                return;
            }

            let horizontal = key === 'ArrowLeft' ? -1 : key === 'ArrowRight' ? 1 : 0;
            let vertical = key === 'ArrowUp' ? -1 : key === 'ArrowDown' ? 1 : 0;
            let edge = key === 'Home' ? -1 : key === 'End' ? 1 : 0;

            if (horizontal === 0 && vertical === 0 && edge === 0)
                return;

            // The keys are handled here, so the page does not scroll.
            event.preventDefault();

            // In a right-to-left page the next day is on the left.
            if (getComputedStyle(el).direction === 'rtl')
                horizontal = -horizontal;

            let target = null;

            if (isDay || isPickerDay) {
                // Days are in date order; a row is one week. Home and End go to the ends of the week.
                let cells = isDay
                    ? [...root.querySelectorAll('.bb-calendar-month .bb-calendar-day')]
                    : [...el.parentElement.querySelectorAll('button[data-bb-date]')];
                let columns = isDay ? el.parentElement.querySelectorAll('.bb-calendar-day').length : 7;
                let index = cells.indexOf(el);
                let rowStart = index - index % columns;

                target = edge !== 0
                    ? cells[edge < 0 ? rowStart : Math.min(rowStart + columns, cells.length) - 1]
                    : cells[index + horizontal + vertical * columns];
            } else if (isAllDay) {
                let cells = [...root.querySelectorAll('.bb-calendar-allday-cell')];
                let index = cells.indexOf(el);

                if (vertical > 0) {
                    // Down from the all-day row goes to the first time slot in view on that day.
                    let slots = [...root.querySelectorAll(`.bb-calendar-day-column[data-bb-date="${el.dataset.bbDate}"] .bb-calendar-slot`)];
                    let scrollEl = root.querySelector('.bb-calendar-timegrid-scroll');
                    let top = scrollEl == null ? 0 : scrollEl.getBoundingClientRect().top;

                    target = slots.find(slot => slot.getBoundingClientRect().top >= top - 1) ?? slots[0];
                } else if (vertical === 0) {
                    target = edge !== 0 ? cells[edge < 0 ? 0 : cells.length - 1] : cells[index + horizontal];
                }
            } else {
                let column = el.parentElement;
                let slots = [...column.querySelectorAll('.bb-calendar-slot')];
                let index = slots.indexOf(el);

                if (edge !== 0) {
                    target = slots[edge < 0 ? 0 : slots.length - 1];
                } else if (vertical !== 0) {
                    // Up from the first slot goes to the day's all-day cell.
                    target = index + vertical < 0
                        ? root.querySelector(`.bb-calendar-allday-cell[data-bb-date="${column.dataset.bbDate}"]`)
                        : slots[index + vertical];
                } else {
                    let columns = [...root.querySelectorAll('.bb-calendar-day-column')];

                    target = columns[columns.indexOf(column) + horizontal]?.querySelector(`.bb-calendar-slot[data-bb-minutes="${el.dataset.bbMinutes}"]`);
                }
            }

            if (target != null)
                target.focus();
        },
        onPointerDown: (instance, event) => {
            let calendar = window.blazorBootstrap.calendar;
            let options = instance.options;
            let root = instance.root;

            instance.suppressClickUntil = 0;

            if (!options || root == null || instance.drag || event.button !== 0 || !(event.target instanceof Element))
                return;

            // The toolbar, the popups, and the event lists are not places to drag.
            if (event.target.closest('.bb-calendar-toolbar, .bb-calendar-more, .bb-calendar-more-list, .bb-calendar-more-backdrop, .bb-calendar-day-list, .bb-calendar-agenda'))
                return;

            let drag;
            let eventEl = event.target.closest('[data-bb-event-key]');

            if (eventEl != null && root.contains(eventEl)) {
                let parent = eventEl.parentElement;
                let isBlock = parent.classList.contains('bb-calendar-day-column');

                if (!isBlock && !parent.classList.contains('bb-calendar-month-week') && !parent.classList.contains('bb-calendar-allday'))
                    return;

                let mode = calendar.getEventDragMode(instance, eventEl, isBlock, event);
                if (mode == null)
                    return;

                drag = {
                    column: isBlock ? parent : null, end: eventEl.dataset.bbEnd, eventEl: eventEl, firstDay: eventEl.dataset.bbFirstDay, isBlock: isBlock,
                    key: parseInt(eventEl.dataset.bbEventKey), lastDay: eventEl.dataset.bbLastDay, mode: mode, start: eventEl.dataset.bbStart
                };
            } else {
                if (!options.allowRangeSelection)
                    return;

                drag = { mode: 'select' };
            }

            drag.origin = calendar.hitTest(root, event.clientX, event.clientY);
            if (drag.origin == null)
                return;

            drag.active = false;
            drag.pointerId = event.pointerId;
            drag.result = null;
            drag.touch = event.pointerType === 'touch';
            drag.x = event.clientX;
            drag.y = event.clientY;
            instance.drag = drag;

            if (drag.touch) {
                drag.holdTimer = setTimeout(() => {
                    if (instance.drag === drag && !drag.active) {
                        calendar.startDrag(instance);
                        calendar.updateDrag(instance, drag.x, drag.y);
                    }
                }, calendar.holdDelay);
            }
        },
        onPointerMove: (instance, event) => {
            let calendar = window.blazorBootstrap.calendar;
            let drag = instance.drag;

            if (!drag || event.pointerId !== drag.pointerId)
                return;

            if (!drag.active) {
                let distance = Math.hypot(event.clientX - drag.x, event.clientY - drag.y);

                if (drag.touch) {
                    // The finger moved before the hold ended: it is scrolling, not dragging.
                    if (distance > 10)
                        calendar.endDrag(instance);

                    return;
                }

                if (distance < calendar.dragThreshold)
                    return;

                calendar.startDrag(instance);
            }

            event.preventDefault();
            calendar.updateDrag(instance, event.clientX, event.clientY);
        },
        reportClock: (instance) => {
            // "Today" and "now" are the user's: the browser tells .NET what its clock says, so a Server app
            // does not show the server's day and time to a user in another time zone.
            let calendar = window.blazorBootstrap.calendar;
            let now = new Date();

            instance.clockDate = calendar.formatDate(now);

            if (!instance.dotNetHelper)
                return;

            let time = [now.getHours(), now.getMinutes(), now.getSeconds()].map(part => String(part).padStart(2, '0')).join(':');

            instance.dotNetHelper.invokeMethodAsync('OnClockJS', `${instance.clockDate}T${time}`).catch(() => { });
        },
        retryScroll: (instance) => {
            if (instance.pendingScrollMinutes == null)
                return;

            instance.scrollAttempts = 0;
            window.blazorBootstrap.calendar.scrollToTime(instance.elementId, instance.pendingScrollMinutes);
        },
        scrollToTime: (elementId, minutes) => {
            let instance = window.blazorBootstrap.calendar.instances[elementId];
            let root = document.getElementById(elementId);
            if (!instance || !instance.options || root == null)
                return;

            let scrollEl = root.querySelector('.bb-calendar-timegrid-scroll');
            let slotEl = root.querySelector('.bb-calendar-slot');
            let slotHeight = slotEl == null ? 0 : slotEl.getBoundingClientRect().height;

            // No time grid, or a hidden one: keep the request. It is tried again a few times shortly after
            // (a tab pane is often shown right after it renders), and whenever the calendar gets a size.
            if (scrollEl == null || slotHeight === 0) {
                instance.pendingScrollMinutes = instance.options.hasGrid ? minutes : null;

                if (instance.pendingScrollMinutes != null && instance.scrollAttempts < 20) {
                    instance.scrollAttempts++;
                    setTimeout(() => {
                        if (window.blazorBootstrap.calendar.instances[elementId] === instance && instance.pendingScrollMinutes != null)
                            window.blazorBootstrap.calendar.scrollToTime(elementId, instance.pendingScrollMinutes);
                    }, 250);
                }

                return;
            }

            instance.pendingScrollMinutes = null;
            instance.scrollAttempts = 0;
            scrollEl.scrollTop = (minutes - instance.options.dayStart) / instance.options.slotMinutes * slotHeight;
        },
        shiftDateTime: (dateTimeText, days) =>
            `${window.blazorBootstrap.calendar.addDays(dateTimeText.substring(0, 10), days)}${dateTimeText.substring(10)}`,
        showPreview: (instance, result) => {
            let calendar = window.blazorBootstrap.calendar;

            calendar.clearPreview(instance);

            if (!result)
                return;

            if (result.allDay) {
                // Dates in the yyyy-MM-dd form compare correctly as text.
                instance.highlighted = [...instance.root.querySelectorAll('.bb-calendar-day[data-bb-date], .bb-calendar-allday-cell[data-bb-date]')]
                    .filter(el => el.dataset.bbDate >= result.firstDay && el.dataset.bbDate <= result.lastDay);
                instance.highlighted.forEach(el => el.classList.add('bb-calendar-drop-target'));

                return;
            }

            // The preview of a timed range is the calendar's own element on the page body, placed over the slots it covers.
            // It is built with DOM methods and holds no text, so nothing from an event title can run as markup.
            let slots = [...result.column.querySelectorAll('.bb-calendar-slot')];
            let firstSlot = slots.find(el => parseInt(el.dataset.bbMinutes) >= result.fromMinutes);
            let lastSlot = slots.filter(el => parseInt(el.dataset.bbMinutes) < result.toMinutes).pop();
            if (!firstSlot || !lastSlot)
                return;

            let top = firstSlot.getBoundingClientRect().top;
            let bottom = lastSlot.getBoundingClientRect().bottom;
            let columnRect = result.column.getBoundingClientRect();
            let scrollEl = result.column.closest('.bb-calendar-timegrid-scroll');

            // Slots scrolled out of the grid are not shown.
            if (scrollEl != null) {
                let scrollRect = scrollEl.getBoundingClientRect();
                top = Math.max(top, scrollRect.top);
                bottom = Math.min(bottom, scrollRect.bottom);
            }

            if (bottom <= top)
                return;

            let previewEl = document.createElement('div');
            previewEl.className = 'bb-calendar-drag-preview';
            previewEl.style.left = `${columnRect.left + 1}px`;
            previewEl.style.top = `${top}px`;
            previewEl.style.width = `${Math.max(0, columnRect.width - 2)}px`;
            previewEl.style.height = `${bottom - top}px`;
            document.body.appendChild(previewEl);
            instance.previewEl = previewEl;
        },
        startDrag: (instance) => {
            let drag = instance.drag;

            drag.active = true;
            clearTimeout(drag.holdTimer);
            instance.root.classList.add('bb-calendar-dragging');
            drag.eventEl?.classList.add('bb-calendar-event-dragging');

            try {
                instance.root.setPointerCapture(drag.pointerId);
            } catch {
                // Without capture the drag still works while the pointer stays over the calendar.
            }
        },
        update: (elementId, options) => {
            let instance = window.blazorBootstrap.calendar.instances[elementId];
            if (!instance)
                return;

            instance.options = options;
            window.blazorBootstrap.calendar.updateNowLine(instance);

            if (!options.hasGrid) {
                instance.scrollKey = null;
                return;
            }

            // Scroll to the opening time once per visible period, not each time a setting changes.
            if (options.scrollKey !== instance.scrollKey) {
                instance.scrollKey = options.scrollKey;
                window.blazorBootstrap.calendar.scrollToTime(elementId, options.scrollToMinutes);
            }
        },
        updateDrag: (instance, x, y) => {
            let calendar = window.blazorBootstrap.calendar;
            let drag = instance.drag;

            // A timed selection and a timed resize stay in their own day column; everything else follows the pointer.
            let column = drag.mode === 'select'
                ? (drag.origin.kind === 'slot' ? drag.origin.column : null)
                : (drag.isBlock && drag.mode !== 'move' ? drag.column : null);
            let target = calendar.hitTest(instance.root, x, y, column);

            drag.result = calendar.getResult(instance, drag, target);
            calendar.showPreview(instance, drag.result);
        },
        updateNowLine: (instance) => {
            let root = document.getElementById(instance.elementId);
            if (root == null || !instance.options || !instance.options.hasGrid)
                return;

            let lineEl = root.querySelector('.bb-calendar-now-line');
            if (lineEl == null)
                return;

            // The line shows the time on the user's device.
            let minutes = window.blazorBootstrap.calendar.millisecondsOfDay() / 60000;
            let isVisible = minutes >= instance.options.dayStart && minutes < instance.options.dayEnd;

            // The place is given in slots, as the calendar renders it, so it needs no measured size and is right even while the calendar is hidden.
            lineEl.style.display = isVisible ? '' : 'none';
            if (isVisible)
                lineEl.style.top = `calc(var(--bb-calendar-slot-height) * ${((minutes - instance.options.dayStart) / instance.options.slotMinutes).toFixed(4)})`;
        }
    },
    carousel: {
        cycle: (elementId) => {
            let carouselEl = document.getElementById(elementId);
            if (carouselEl != null)
                bootstrap?.Carousel?.getOrCreateInstance(carouselEl)?.cycle();
        },
        // Element and .NET event listeners by carousel id. Blazor removes the elements before dispose runs on the server,
        // so dispose cannot look them up.
        instances: {},
        dispose: (elementId) => {
            let state = window.blazorBootstrap.carousel.instances[elementId];
            delete window.blazorBootstrap.carousel.instances[elementId];

            let carouselEl = state?.element ?? document.getElementById(elementId);
            if (carouselEl == null)
                return;

            // The component's .NET reference is gone, so no event may call it any more (a slide can still finish below).
            state?.listeners.forEach(([type, handler]) => carouselEl.removeEventListener(type, handler));

            let instance = bootstrap?.Carousel?.getInstance(carouselEl);
            if (instance == null)
                return;

            // Stop autoplay; Bootstrap's dispose does not clear the autoplay timer.
            instance.pause();

            // Bootstrap finishes a slide in a queued callback that reads the instance; disposing first makes it throw.
            // A sliding carousel marks the incoming item with 'carousel-item-next' or 'carousel-item-prev'.
            if (carouselEl.querySelector('.carousel-item-next, .carousel-item-prev') != null) {
                let done = false;
                let finish = () => {
                    if (done)
                        return;
                    done = true;
                    carouselEl.removeEventListener('slid.bs.carousel', finish);
                    instance.pause();
                    instance.dispose();
                };
                carouselEl.addEventListener('slid.bs.carousel', finish);
                setTimeout(finish, 1000); // safety net if no event arrives
                return;
            }

            instance.dispose();
        },
        initialize: (elementId, options, dotNetHelper) => {
            let carouselEl = document.getElementById(elementId);
            if (carouselEl == null)
                return;

            let listeners = [
                ['slid.bs.carousel', (e) => dotNetHelper.invokeMethodAsync('bsSlid', e)],
                ['slide.bs.carousel', (e) => dotNetHelper.invokeMethodAsync('bslide', e)]
            ];
            listeners.forEach(([type, handler]) => carouselEl.addEventListener(type, handler));
            window.blazorBootstrap.carousel.instances[elementId] = { element: carouselEl, listeners };

            bootstrap?.Carousel?.getOrCreateInstance(carouselEl, options);
        },
        next: (elementId) => {
            let carouselEl = document.getElementById(elementId);
            if (carouselEl != null)
                bootstrap?.Carousel?.getOrCreateInstance(carouselEl)?.next();
        },
        nextWhenVisible: (elementId) => {
            let carouselEl = document.getElementById(elementId);
            if (carouselEl != null)
                bootstrap?.Carousel?.getOrCreateInstance(carouselEl)?.nextWhenVisible();
        },
        pause: (elementId) => {
            let carouselEl = document.getElementById(elementId);
            if (carouselEl != null)
                bootstrap?.Carousel?.getOrCreateInstance(carouselEl)?.pause();
        },
        prev: (elementId) => {
            let carouselEl = document.getElementById(elementId);
            if (carouselEl != null)
                bootstrap?.Carousel?.getOrCreateInstance(carouselEl)?.prev();
        },
        to: (elementId, index) => {
            let carouselEl = document.getElementById(elementId);
            if (carouselEl != null)
                bootstrap?.Carousel?.getOrCreateInstance(carouselEl)?.to(index);
        },
    },
    currencyInput: {
        initialize: (elementId, isFloat, allowNegativeNumbers, decimalSeperator) => {
            let currencyEl = document.getElementById(elementId);
            const modifierShortcutKeys = ['a', 'x', 'c', 'v'];

            currencyEl?.addEventListener('keydown', function (event) {

                switch (event.code) {
                    case "Backspace":
                    case "Tab":
                    case "Enter":
                    case "ArrowLeft":
                    case "ArrowUp":
                    case "ArrowRight":
                    case "ArrowDown":
                    case "Delete":
                        return;
                }

                // allow select-all, cut, copy, and paste keys with Ctrl (Windows/Linux) or Cmd (macOS)
                const isModifierPressed = event.ctrlKey || event.metaKey;
                const normalizedKey = event.key.toLowerCase();
                if (isModifierPressed && modifierShortcutKeys.includes(normalizedKey)) {
                    return;
                }

                let validChars = ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9'];

                if (isFloat) {
                    validChars.push(decimalSeperator);
                }

                if (allowNegativeNumbers) {
                    validChars.push('-');
                }

                if (!validChars.includes(event.key))
                    event.preventDefault();
            });

            currencyEl?.addEventListener('beforeinput', function (event) {
                if (event.inputType === 'insertFromPaste' || event.inputType === 'insertFromDrop') {

                    let validChars = ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9'];

                    if (isFloat) {
                        validChars.push(decimalSeperator);
                    }

                    if (allowNegativeNumbers) {
                        validChars.push('-');
                    }

                    if (event.data && event.data.length > 0) {
                        if (blazorBootstrap.hasInvalidChars(event.data, validChars))
                            event.preventDefault();
                    }
                }
            });

            currencyEl?.addEventListener('focusin', function (event) {
                if (currencyEl.dataset.currentValue)
                    currencyEl.value = currencyEl.dataset.currentValue; // assign original value
                else
                    currencyEl.value = ''; // don't assign zero.
            });

            // this event is fired after OnChange event
            currencyEl?.addEventListener('focusout', function (event) {
                // scenario:
                // without changing the value focusout event is triggered
                if (typeof (currencyEl.dataset.currentValue) === 'undefined' || currencyEl.dataset.currentValue === currencyEl.value) {
                    currencyEl.value = currencyEl.dataset.currentFormattedValue; // assign formatted value
                }
            });
        },
        getFormattedValue: (value, locales, options) => {

            let extractedValue = value.toString();
            let parsedValue = Number.parseFloat(extractedValue);

            if (isNaN(parsedValue))
                parsedValue = 0;

            return new Intl.NumberFormat(locales, options).format(parsedValue);
        }
    },
    dateInput: {
        getFormattedValue: (value) => {
            let extractedValue = value.toString();
            if (extractedValue.length === 0)
                return '';

            let isValid = !isNaN(Date.parse(extractedValue));
            if (!isValid)
                return '';

            let _date = new Date(extractedValue);
            return _date.toLocaleDateString();
        },
        setValue: (elementId, value) => {
            document.getElementById(elementId).value = value;
        }
    },
    dropdown: {
        dispose: (elementId) => {
            let dropdownEl = document.getElementById(elementId);
            if (dropdownEl != null) {
                let toggleEl = dropdownEl.querySelector('[data-bs-toggle="dropdown"]') ?? dropdownEl;
                bootstrap?.Dropdown?.getOrCreateInstance(toggleEl)?.dispose();
            }
        },
        hide: (elementId) => {
            let dropdownEl = document.getElementById(elementId);
            if (dropdownEl != null) {
                let toggleEl = dropdownEl.querySelector('[data-bs-toggle="dropdown"]') ?? dropdownEl;
                bootstrap?.Dropdown?.getOrCreateInstance(toggleEl)?.hide();
            }
        },
        initialize: (elementId, dotNetHelper) => {
            let dropdownEl = document.getElementById(elementId);
            if (dropdownEl == null)
                return;

            let toggleEl = dropdownEl.querySelector('[data-bs-toggle="dropdown"]') ?? dropdownEl;

            toggleEl.addEventListener('hide.bs.dropdown', function () {
                dotNetHelper.invokeMethodAsync('bsHideDropdown');
            });
            toggleEl.addEventListener('hidden.bs.dropdown', function () {
                dotNetHelper.invokeMethodAsync('bsHiddenDropdown');
            });
            toggleEl.addEventListener('show.bs.dropdown', function () {
                dotNetHelper.invokeMethodAsync('bsShowDropdown');
            });
            toggleEl.addEventListener('shown.bs.dropdown', function () {
                dotNetHelper.invokeMethodAsync('bsShownDropdown');
            });

            bootstrap?.Dropdown?.getOrCreateInstance(toggleEl);
        },
        show: (elementId) => {
            let dropdownEl = document.getElementById(elementId);
            if (dropdownEl != null) {
                let toggleEl = dropdownEl.querySelector('[data-bs-toggle="dropdown"]') ?? dropdownEl;
                bootstrap?.Dropdown?.getOrCreateInstance(toggleEl)?.show();
            }
        },
        toggle: (elementId) => {
            let dropdownEl = document.getElementById(elementId);
            if (dropdownEl != null) {
                let toggleEl = dropdownEl.querySelector('[data-bs-toggle="dropdown"]') ?? dropdownEl;
                bootstrap?.Dropdown?.getOrCreateInstance(toggleEl)?.toggle();
            }
        },
        update: (elementId) => {
            let dropdownEl = document.getElementById(elementId);
            if (dropdownEl != null) {
                let toggleEl = dropdownEl.querySelector('[data-bs-toggle="dropdown"]') ?? dropdownEl;
                bootstrap?.Dropdown?.getOrCreateInstance(toggleEl)?.update();
            }
        }
    },
    iconPicker: {
        itemSelector: '[data-bb-icon-picker-item]',
        initializedMenus: new WeakSet(),
        listeningForKeys: false,
        update: (root, focusSearch) => {
            const trigger = root?.querySelector('[data-bs-toggle="dropdown"]');
            const menu = trigger?.nextElementSibling;
            if (!menu?.classList.contains('show'))
                return;

            const picker = window.blazorBootstrap.iconPicker;
            if (!picker.listeningForKeys) {
                // Bootstrap handles dropdown arrow keys on document capture. Handle the grid keys before they reach it.
                window.addEventListener('keydown', picker.handleKeyDown, true);
                picker.listeningForKeys = true;
            }

            if (!picker.initializedMenus.has(menu)) {
                picker.initializedMenus.add(menu);
                menu.addEventListener('focusin', event => {
                    const item = event.target.closest(picker.itemSelector);
                    if (!item)
                        return;

                    const previous = menu.querySelector(`${picker.itemSelector}[tabindex="0"]`);
                    if (previous)
                        previous.tabIndex = -1;

                    item.tabIndex = 0;
                });
            }

            bootstrap.Dropdown.getInstance(trigger)?.update();
            if (focusSearch)
                menu.querySelector('input[type="search"]')?.focus();
        },
        handleKeyDown: event => {
            const menu = event.target.closest?.('.bb-icon-picker-menu.show');
            if (!menu || event.isComposing)
                return;

            const picker = window.blazorBootstrap.iconPicker;
            if (event.key === 'Enter' && event.target.matches('input[type="search"]')) {
                event.preventDefault();
                menu.querySelector(`${picker.itemSelector}[tabindex="0"]`)?.focus();
                return;
            }

            if (event.target.matches('select') && (event.key === 'ArrowUp' || event.key === 'ArrowDown')) {
                event.stopPropagation();
                return;
            }

            const item = event.target.closest(picker.itemSelector);
            const navigationKeys = ['ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown', 'Home', 'End'];
            if (!item || !navigationKeys.includes(event.key))
                return;

            event.preventDefault();
            event.stopPropagation();
            const items = [...menu.querySelectorAll(picker.itemSelector)];
            picker.getNextItem(items, item, event.key)?.focus();
        },
        getNextItem: (items, item, key) => {
            if (key === 'Home' || key === 'End')
                return items[key === 'Home' ? 0 : items.length - 1];

            const index = items.indexOf(item);
            if (key === 'ArrowLeft' || key === 'ArrowRight') {
                const rtl = getComputedStyle(item).direction === 'rtl';
                const offset = (key === 'ArrowRight') !== rtl ? 1 : -1;
                return items[index + offset];
            }

            const rows = key === 'ArrowDown' ? items.slice(index + 1) : items.slice(0, index).reverse();
            const nextRow = rows.find(candidate => candidate.offsetTop !== item.offsetTop)?.offsetTop;
            if (nextRow === undefined)
                return;

            const distance = candidate => Math.abs(candidate.offsetLeft - item.offsetLeft);
            return rows.filter(candidate => candidate.offsetTop === nextRow)
                .reduce((closest, candidate) => distance(candidate) < distance(closest) ? candidate : closest);
        }
    },
    googlemaps: {
        apiLoaded: false,
        addMarker: (elementId, marker, dotNetHelper) => {
            let mapInstance = window.blazorBootstrap.googlemaps.get(elementId);
            if (mapInstance) {
                let map = mapInstance.map;
                let clickable = mapInstance.clickable;
                let _content;

                if (marker.pinElement) {
                    if (marker.pinElement.useIconFonts) {
                        const content = document.createElement("div");
                        const icon = document.createElement("i");
                        const scale = marker.pinElement.scale ?? 1;

                        content.classList.add("bb-google-marker-content");
                        content.style.alignItems = "center";
                        content.style.backgroundColor = marker.pinElement.background;
                        content.style.border = `2px solid ${marker.pinElement.borderColor ?? "transparent"}`;
                        content.style.borderRadius = "50%";
                        content.style.boxSizing = "border-box";
                        content.style.color = marker.pinElement.glyphColor;
                        content.style.display = "flex";
                        content.style.height = `${48 * scale}px`;
                        content.style.justifyContent = "center";
                        content.style.width = `${48 * scale}px`;

                        icon.className = marker.pinElement.glyph ?? "";
                        content.append(icon);
                        _content = content;
                    } else {
                        const pinOptions = {
                            background: marker.pinElement.background,
                            borderColor: marker.pinElement.borderColor,
                            glyphColor: marker.pinElement.glyphColor,
                            scale: marker.pinElement.scale,
                        };

                        if (marker.pinElement.glyphSrc) {
                            pinOptions.glyphSrc = marker.pinElement.glyphSrc;
                        } else {
                            pinOptions.glyphText = marker.pinElement.glyphText ?? (typeof marker.pinElement.glyph === "string" ? marker.pinElement.glyph : undefined);
                        }

                        _content = new google.maps.marker.PinElement(pinOptions);
                    }
                }
                else if (marker.content) {
                    _content = document.createElement("div");
                    _content.classList.add("bb-google-marker-content");
                    _content.innerHTML = marker.content;
                }

                const markerEl = new google.maps.marker.AdvancedMarkerElement({
                    map,
                    position: marker.position,
                    title: marker.title,
                    gmpClickable: clickable
                });

                if (_content)
                    markerEl.append(_content);

                window.blazorBootstrap.googlemaps.markerEls[elementId].push(markerEl);

                // add a click listener for each marker, and set up the info window.
                if (clickable) {
                    markerEl.addEventListener("gmp-click", () => {
                        const infoWindow = new google.maps.InfoWindow();
                        infoWindow.close();
                        infoWindow.setContent(markerEl.title);
                        infoWindow.open(markerEl.map, markerEl);
                        dotNetHelper.invokeMethodAsync('OnMarkerClickJS', marker);
                    });
                }
            }
        },
        create: (elementId, map, zoom, center, markers, clickable) => {
            window.blazorBootstrap.googlemaps.instances[elementId] = {
                map: map,
                zoom: zoom,
                center: center,
                markers: markers,
                clickable: clickable
            };
        },
        get: (elementId) => {
            return window.blazorBootstrap.googlemaps.instances[elementId];
        },
        initialize: (elementId, zoom, center, markers, clickable, dotNetHelper) => {
            if (!window.blazorBootstrap.googlemaps.apiLoaded) {
                window.blazorBootstrap.googlemaps.pendingInitializations[elementId] = { center, clickable, dotNetHelper, markers, zoom };
                return;
            }

            const element = document.getElementById(elementId);
            if (!element)
                return;

            window.blazorBootstrap.googlemaps.markerEls[elementId] = window.blazorBootstrap.googlemaps.markerEls[elementId] ?? [];

            let mapOptions = { center: center, zoom: zoom, mapId: elementId };
            let map = new google.maps.Map(element, mapOptions);

            window.blazorBootstrap.googlemaps.create(elementId, map, zoom, center, markers, clickable);

            if (markers) {
                for (const marker of markers) {
                    window.blazorBootstrap.googlemaps.addMarker(elementId, marker, dotNetHelper);
                }
            }
        },
        instances: {},
        markerEls: {},
        onApiLoaded: () => {
            window.blazorBootstrap.googlemaps.apiLoaded = true;

            const pendingInitializations = Object.entries(window.blazorBootstrap.googlemaps.pendingInitializations);
            window.blazorBootstrap.googlemaps.pendingInitializations = {};

            for (const [elementId, { center, clickable, dotNetHelper, markers, zoom }] of pendingInitializations) {
                window.blazorBootstrap.googlemaps.initialize(elementId, zoom, center, markers, clickable, dotNetHelper);
            }
        },
        pendingInitializations: {},
        updateMarkers: (elementId, markers, dotNetHelper) => {
            let markerEls = window.blazorBootstrap.googlemaps.markerEls[elementId] ?? [];

            // delete the markers
            if (markerEls.length > 0) {
                for (const markerEl of markerEls) {
                    markerEl.setMap(null);
                }
            }

            if (markers) {
                for (const marker of markers) {
                    window.blazorBootstrap.googlemaps.addMarker(elementId, marker, dotNetHelper);
                }
            }
        }
    },
    grid: {
        checkOrUnCheckAll: (cssSelector, isChecked) => {
            let chkEls = document.querySelectorAll(cssSelector);
            if (chkEls.length === 0)
                return;

            chkEls.forEach((ele, index) => {
                ele.checked = isChecked;
            });
        },
        // Saves text as a file through a temporary object URL; used by the grid's CSV export.
        // The byte order mark lets spreadsheet apps read the CSV as UTF-8.
        downloadFile: (fileName, mimeType, text) => {
            let blob = new Blob(['\uFEFF', text], { type: mimeType });
            let url = URL.createObjectURL(blob);
            let link = document.createElement('a');
            link.href = url;
            link.download = fileName;
            link.style.display = 'none';
            document.body.appendChild(link);
            link.click();
            link.remove();
            setTimeout(() => URL.revokeObjectURL(url), 0);
        },
        scroll: (elementId) => {
            let tableEl = document.getElementById(elementId);
            if (tableEl === null)
                return;

            if (tableEl.parentElement.scrollLeft === 0) {
                let colEls = tableEl.querySelectorAll('.freeze-column');
                if (colEls.length === 0)
                    return;

                colEls.forEach((e, i) => {
                    e.classList.remove('freeze-column-active');
                });
            }
            else if (tableEl.parentElement.scrollLeft > 0) {
                let colEls = tableEl.querySelectorAll('.freeze-column');
                if (colEls.length === 0)
                    return;

                colEls.forEach((e, i) => {
                    e.classList.add('freeze-column-active');
                });
            }
        },
        setSelectAllCheckboxState: (elementId, state) => {
            let checkboxEl = document.getElementById(elementId);
            if (checkboxEl != null) {
                if (state === 1) { // checked 
                    checkboxEl.checked = true;
                    checkboxEl.indeterminate = false;
                }
                else if (state === 2) { // unchecked
                    checkboxEl.checked = false;
                    checkboxEl.indeterminate = false;
                }
                else if (state === 3) { // indeterminate
                    checkboxEl.checked = false;
                    checkboxEl.indeterminate = true;
                }
            }
        },
    },
    listGroup: {
        // Element references by list id. Blazor removes the elements before dispose runs on the server, so dispose cannot look them up.
        instances: {},
        dispose: (elementId) => {
            let state = window.blazorBootstrap.listGroup.instances[elementId];
            if (state == null)
                return;

            delete window.blazorBootstrap.listGroup.instances[elementId];

            state.listeners.forEach(([target, type, handler]) => target.removeEventListener(type, handler));
            state.tabEls.forEach((tabEl) => bootstrap?.Tab?.getInstance(tabEl)?.dispose());
        },
        initializeListbox: (elementId) => {
            window.blazorBootstrap.listGroup.dispose(elementId); // also called again when the list element was replaced

            let listEl = document.getElementById(elementId);
            if (listEl == null)
                return;

            // Arrow keys, Home, and End move focus between the enabled options and keep a single tab stop.
            let handler = (event) => {
                let options = [...listEl.querySelectorAll(':scope > [role="option"]:not(:disabled)')];
                let index = options.indexOf(document.activeElement);
                if (index < 0)
                    return;

                let next = null;
                switch (event.key) {
                    case 'ArrowDown':
                    case 'ArrowRight':
                        next = options[Math.min(index + 1, options.length - 1)];
                        break;
                    case 'ArrowUp':
                    case 'ArrowLeft':
                        next = options[Math.max(index - 1, 0)];
                        break;
                    case 'Home':
                        next = options[0];
                        break;
                    case 'End':
                        next = options[options.length - 1];
                        break;
                    default:
                        return;
                }

                event.preventDefault();
                window.blazorBootstrap.listGroup.setTabStop(listEl, next);
                next.focus();
            };

            // An option focused by a click becomes the tab stop too.
            let focusHandler = (event) => {
                if (event.target.parentElement === listEl && event.target.getAttribute('role') === 'option')
                    window.blazorBootstrap.listGroup.setTabStop(listEl, event.target);
            };

            listEl.addEventListener('keydown', handler);
            listEl.addEventListener('focusin', focusHandler);
            window.blazorBootstrap.listGroup.instances[elementId] = { listEl: listEl, listeners: [[listEl, 'keydown', handler], [listEl, 'focusin', focusHandler]], tabEls: [] };
            window.blazorBootstrap.listGroup.syncListbox(elementId);
        },
        initializeTabs: (elementId, dotNetHelper) => {
            let previousActiveId = window.blazorBootstrap.listGroup.instances[elementId]?.activeTabEl?.id ?? null;
            window.blazorBootstrap.listGroup.dispose(elementId); // also called again when tabs were added or removed

            let listEl = document.getElementById(elementId);
            if (listEl == null)
                return;

            // activeTabEl is the tab Bootstrap shows, so the group can put it back if a Blazor render rewrites a tab's or pane's class
            // (for example a changed pane Class). It is taken from 'shown': Bootstrap fires 'hide' and 'show' before it checks whether a
            // listener cancelled the switch, but fires the tab's 'shown' (synchronously; tab buttons do not fade) only for a switch that
            // went ahead.
            let state = { listeners: [], tabEls: [...listEl.querySelectorAll('[data-bs-toggle="list"]')], activeTabEl: null };
            let nameOf = (el) => el?.getAttribute('data-bb-name') ?? null;
            let listen = (type, callback) => {
                let handler = (event) => {
                    if (state.tabEls.includes(event.target))
                        callback(event);
                };
                listEl.addEventListener(type, handler);
                state.listeners.push([listEl, type, handler]);
            };

            // event.target is the tab being shown (or hidden); event.relatedTarget is the other tab.
            // A lost Server connection rejects the .NET calls; the tabs keep working, so the rejection is ignored.
            listen('show.bs.tab', (event) => dotNetHelper.invokeMethodAsync('bsShowTab', nameOf(event.target), nameOf(event.relatedTarget)).catch(() => { }));
            listen('shown.bs.tab', (event) => {
                state.activeTabEl = event.target;
                dotNetHelper.invokeMethodAsync('bsShownTab', nameOf(event.target), nameOf(event.relatedTarget)).catch(() => { });
            });
            listen('hide.bs.tab', (event) => dotNetHelper.invokeMethodAsync('bsHideTab', nameOf(event.relatedTarget), nameOf(event.target)).catch(() => { }));
            listen('hidden.bs.tab', (event) => {
                // Bootstrap fires the old tab's 'hidden' before it activates the new one, and only for a switch that went ahead, so the
                // incoming tab is already the shown one: a render from an OnHidden handler (synchronous on WebAssembly) must not put the
                // old tab back.
                if (event.relatedTarget != null && state.tabEls.includes(event.relatedTarget))
                    state.activeTabEl = event.relatedTarget;
                dotNetHelper.invokeMethodAsync('bsHiddenTab', nameOf(event.relatedTarget), nameOf(event.target)).catch(() => { });
            });

            // Bootstrap creates Tab instances for active tabs only on window load; create them so arrow keys work in the tab list.
            state.tabEls.forEach((tabEl) => bootstrap?.Tab?.getOrCreateInstance(tabEl));

            window.blazorBootstrap.listGroup.instances[elementId] = state;

            // Keep the tab that was shown before this re-initialize when it is still there, else the one the page marks active.
            state.activeTabEl = state.tabEls.find((tabEl) => tabEl.id === previousActiveId)
                ?? state.tabEls.find((tabEl) => tabEl.classList.contains('active'))
                ?? null;

            if (state.activeTabEl == null) {
                // The shown pane was removed: show the first enabled tab, so a pane is visible and the tab list keeps a tab stop.
                let firstEnabled = state.tabEls.find((tabEl) => !tabEl.disabled);
                if (firstEnabled != null)
                    bootstrap?.Tab?.getOrCreateInstance(firstEnabled)?.show();
            }
            else
                window.blazorBootstrap.listGroup.syncTabs(elementId);
        },
        syncTabs: (elementId) => {
            // Called after each render in tab mode. Blazor writes a tab's or pane's whole class when another part of it changes (Class,
            // Fade); put Bootstrap's state back: only the shown tab and its pane are active. Writes nothing when the page already agrees.
            let state = window.blazorBootstrap.listGroup.instances[elementId];
            if (state?.activeTabEl == null || !state.activeTabEl.isConnected)
                return;

            state.tabEls.forEach((tabEl) => {
                let isActive = tabEl === state.activeTabEl;
                let paneEl = document.querySelector(tabEl.getAttribute('data-bs-target'));

                if (tabEl.classList.contains('active') !== isActive) {
                    tabEl.classList.toggle('active', isActive);
                    tabEl.setAttribute('aria-selected', isActive ? 'true' : 'false');
                    if (isActive)
                        tabEl.removeAttribute('tabindex');
                    else
                        tabEl.setAttribute('tabindex', '-1');
                }

                if (paneEl == null)
                    return;
                if (isActive) {
                    if (!paneEl.classList.contains('active'))
                        paneEl.classList.add('active');
                    // During a fade-in Bootstrap adds 'show' after its fade delay; adding it here only starts the fade a little earlier.
                    if (!paneEl.classList.contains('show'))
                        paneEl.classList.add('show');
                }
                else if (paneEl.classList.contains('active') || paneEl.classList.contains('show'))
                    paneEl.classList.remove('active', 'show');
            });
        },
        getPaneOrder: (elementId) => {
            // The pane elements are in markup order; the group orders its tabs to match.
            // Panes may sit inside wrapper elements; panes of a nested tab list belong to its own .tab-content.
            let contentEl = document.getElementById(elementId)?.closest('.row')?.querySelector('.tab-content');
            return contentEl == null
                ? null
                : [...contentEl.querySelectorAll('.tab-pane')].filter((paneEl) => paneEl.parentElement.closest('.tab-content') === contentEl).map((paneEl) => paneEl.id);
        },
        setTabStop: (listEl, optionEl) => {
            // Exactly one option is reachable by Tab (WAI-ARIA listbox); arrow keys reach the rest.
            listEl.querySelectorAll(':scope > [role="option"]').forEach((el) => el.setAttribute('tabindex', el === optionEl ? '0' : '-1'));
        },
        showTab: (tabId) => {
            let tabEl = document.getElementById(tabId);
            if (tabEl != null)
                bootstrap?.Tab?.getOrCreateInstance(tabEl)?.show();
        },
        syncListbox: (elementId) => {
            // Called after each render: the tab stop is the focused option, else the first selected enabled option, else the first enabled one.
            let state = window.blazorBootstrap.listGroup.instances[elementId];
            let listEl = state?.listEl;
            if (listEl == null || !listEl.isConnected)
                return;

            let options = [...listEl.querySelectorAll(':scope > [role="option"]:not(:disabled)')];
            let tabStop = options.find((el) => el === document.activeElement)
                ?? options.find((el) => el.getAttribute('aria-selected') === 'true')
                ?? options[0]
                ?? null;
            window.blazorBootstrap.listGroup.setTabStop(listEl, tabStop);
        }
    },
    mindMap: {
        instances: {},
        dispose: (elementId) => {
            let instance = window.blazorBootstrap.mindMap.instances[elementId];
            if (!instance)
                return;

            instance.tree.removeEventListener('keydown', instance.onKeyDown);
            instance.canvas.removeEventListener('pointerdown', instance.onPointerDown);
            instance.canvas.removeEventListener('pointermove', instance.onPointerMove);
            instance.canvas.removeEventListener('pointerup', instance.onPointerEnd);
            instance.canvas.removeEventListener('pointercancel', instance.onPointerEnd);
            instance.canvas.classList.remove('bb-mind-map-panning');
            delete window.blazorBootstrap.mindMap.instances[elementId];
        },
        initialize: (elementId, allowPan) => {
            let canvas = document.getElementById(elementId + '-canvas');
            let tree = document.getElementById(elementId + '-tree');
            if (canvas == null || tree == null)
                return;

            window.blazorBootstrap.mindMap.dispose(elementId);

            // Keys the tree handles itself; stop them from scrolling the page.
            let treeKeys = ['ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight', 'Home', 'End', 'Enter', ' '];
            let instance = { allowPan: allowPan, canvas: canvas, pan: null, tree: tree };

            instance.onKeyDown = (event) => {
                if (treeKeys.includes(event.key) && event.target.getAttribute('role') === 'treeitem')
                    event.preventDefault();
            };
            instance.onPointerDown = (event) => {
                if (!instance.allowPan || event.button !== 0 || event.pointerType === 'touch')
                    return;
                if (event.target.closest('.bb-mind-map-card, button, input, a, select, textarea'))
                    return;

                instance.pan = { x: event.clientX, y: event.clientY, left: canvas.scrollLeft, top: canvas.scrollTop, pointerId: event.pointerId };
                canvas.setPointerCapture(event.pointerId);
                canvas.classList.add('bb-mind-map-panning');
            };
            instance.onPointerMove = (event) => {
                if (!instance.pan || event.pointerId !== instance.pan.pointerId)
                    return;

                canvas.scrollLeft = instance.pan.left - (event.clientX - instance.pan.x);
                canvas.scrollTop = instance.pan.top - (event.clientY - instance.pan.y);
            };
            instance.onPointerEnd = () => {
                instance.pan = null;
                canvas.classList.remove('bb-mind-map-panning');
            };

            tree.addEventListener('keydown', instance.onKeyDown);
            canvas.addEventListener('pointerdown', instance.onPointerDown);
            canvas.addEventListener('pointermove', instance.onPointerMove);
            canvas.addEventListener('pointerup', instance.onPointerEnd);
            canvas.addEventListener('pointercancel', instance.onPointerEnd);
            window.blazorBootstrap.mindMap.instances[elementId] = instance;
        },
        scrollRootIntoView: (elementId, direction) => {
            let canvas = document.getElementById(elementId + '-canvas');
            let rootCard = document.getElementById(elementId + '-n-0-c');
            if (canvas == null || rootCard == null)
                return;

            // Keep the root at its own edge (Right, Left, Down, Up) and centre it on the other axis.
            let canvasRect = canvas.getBoundingClientRect();
            let rootRect = rootCard.getBoundingClientRect();
            let centreX = canvas.scrollLeft + (rootRect.left + rootRect.width / 2) - (canvasRect.left + canvasRect.width / 2);
            let centreY = canvas.scrollTop + (rootRect.top + rootRect.height / 2) - (canvasRect.top + canvasRect.height / 2);

            canvas.scrollLeft = direction === 'Right' ? 0 : direction === 'Left' ? canvas.scrollWidth : centreX;
            canvas.scrollTop = direction === 'Down' ? 0 : direction === 'Up' ? canvas.scrollHeight : centreY;
        },
        update: (elementId, allowPan) => {
            let instance = window.blazorBootstrap.mindMap.instances[elementId];
            if (instance)
                instance.allowPan = allowPan;
        }
    },
    modal: {
        initialize: (elementId, useStaticBackdrop, closeOnEscape, dotNetHelper) => {
            let modalEl = document.getElementById(elementId);
            if (modalEl == null)
                return;

            // Registered first, so focus is back before .NET hears of 'hidden' and an OnHidden handler that moves focus wins.
            window.blazorBootstrap.modal.watchFocusReturn(modalEl, 'modal');

            modalEl.addEventListener('show.bs.modal', function () {
                dotNetHelper.invokeMethodAsync('bsShowModal');
            });
            modalEl.addEventListener('shown.bs.modal', function () {
                dotNetHelper.invokeMethodAsync('bsShownModal');
            });
            modalEl.addEventListener('hide.bs.modal', function () {
                dotNetHelper.invokeMethodAsync('bsHideModal');
            });
            modalEl.addEventListener('hidden.bs.modal', function () {
                dotNetHelper.invokeMethodAsync('bsHiddenModal');
            });
            modalEl.addEventListener('hidePrevented.bs.modal', function () {
                dotNetHelper.invokeMethodAsync('bsHidePreventedModal');
            });

            window.blazorBootstrap.modal.trackOverlays();
            window.blazorBootstrap.modal.trackInput();

            let options = { backdrop: useStaticBackdrop ? 'static' : true, keyboard: closeOnEscape };
            bootstrap?.Modal?.getOrCreateInstance(modalEl, options);
        },
        show: (elementId) => {
            let modalEl = document.getElementById(elementId);
            if (modalEl != null)
                bootstrap?.Modal?.getOrCreateInstance(modalEl)?.show();
        },
        hide: (elementId) => {
            let modalEl = document.getElementById(elementId);
            if (modalEl != null)
                bootstrap?.Modal?.getOrCreateInstance(modalEl)?.hide();
        },
        dispose: (elementId) => {
            let modalEl = document.getElementById(elementId);
            if (modalEl != null) {
                modalEl.bbFocusReturnEls = null;
                bootstrap?.Modal?.getOrCreateInstance(modalEl)?.dispose();
                // This can run before Blazor removes the element (on WebAssembly, and on the server when this call
                // arrives before the render batch), so stop counting it as open now.
                window.blazorBootstrap.modal.openOverlays.delete(modalEl);
            }

            setTimeout(() => window.blazorBootstrap.modal.releasePage(), 0);
        },
        // Bootstrap returns focus only to a data-bs-toggle trigger. For a Modal or Offcanvas opened from code, remember what
        // had focus when it began to open (usually the button that opened it) and return focus to it once it is hidden.
        // `type` is 'modal' or 'offcanvas'. Only the overlay's own events count, not a nested one's.
        watchFocusReturn: (overlayEl, type) => {
            let modal = window.blazorBootstrap.modal;
            overlayEl.addEventListener(`show.bs.${type}`, (event) => {
                if (event.target !== overlayEl)
                    return;
                modal.rememberFocusReturn(overlayEl);
                // A listener that runs after this one (on the document, say) may cancel the show; then forget what this
                // show remembered, unless a later show in the same task has replaced it.
                let returnEls = overlayEl.bbFocusReturnEls;
                queueMicrotask(() => {
                    if (event.defaultPrevented && overlayEl.bbFocusReturnEls === returnEls)
                        overlayEl.bbFocusReturnEls = null;
                });
            });
            overlayEl.addEventListener(`hidden.bs.${type}`, (event) => {
                if (event.target === overlayEl)
                    modal.returnFocus(overlayEl);
            });
        },
        // The latest pointer press (a weak reference to its target, and its time) and whether the latest input was a
        // pointer or not, for rememberFocusReturn and returnFocus.
        lastPointerDown: null,
        isPointerInput: false,
        isTrackingInput: false,
        trackInput: () => {
            let modal = window.blazorBootstrap.modal;
            if (modal.isTrackingInput)
                return;
            modal.isTrackingInput = true;

            document.addEventListener('pointerdown', (event) => {
                // The element really pressed, also inside an open shadow root (event.target is retargeted to the host).
                // Weak, so a press on a page Blazor has since navigated away from does not keep that page in memory.
                let target = event.composedPath?.()[0] ?? event.target;
                modal.lastPointerDown = { target: typeof WeakRef === 'function' ? new WeakRef(target) : null, time: Date.now() };
                modal.isPointerInput = true;
            }, true);
            document.addEventListener('keydown', () => {
                modal.isPointerInput = false;
            }, true);
            // A click with no pointer behind it: from the keyboard, from code, or a screen reader's virtual cursor. A mouse
            // click on a <label> also sends its control a click with detail 0 right after the press, so one within a
            // second of a press on the same element, inside it, around it or on one of its labels still counts as pointer.
            document.addEventListener('click', (event) => {
                if (event.detail !== 0)
                    return;
                let pointerDown = modal.lastPointerDown;
                let pressedEl = pointerDown != null && Date.now() - pointerDown.time < 1000 ? pointerDown.target?.deref() : null;
                let clickedEl = event.composedPath?.()[0] ?? event.target;
                let isFromPress = pressedEl != null && clickedEl != null
                    && (modal.composedContains(pressedEl, clickedEl) || modal.composedContains(clickedEl, pressedEl)
                        || [...(clickedEl.labels ?? [])].some(labelEl => modal.composedContains(labelEl, pressedEl)));
                if (!isFromPress)
                    modal.isPointerInput = false;
            }, true);
        },
        // The parent element, stepping from a shadow root to its host, so the next three helpers cross shadow DOM
        // boundaries (contains and closest do not).
        composedParent: (el) => el.parentElement ?? el.getRootNode?.()?.host ?? null,
        composedContains: (containerEl, el) => {
            for (let node = el; node != null; node = window.blazorBootstrap.modal.composedParent(node))
                if (node === containerEl)
                    return true;
            return false;
        },
        composedClosest: (el, selector) => {
            for (let node = el; node != null; node = window.blazorBootstrap.modal.composedParent(node))
                if (node.matches?.(selector))
                    return node;
            return null;
        },
        // The focused element, inside open shadow roots too (document.activeElement stops at the shadow host).
        deepActiveElement: () => {
            let el = document.activeElement;
            while (el?.shadowRoot?.activeElement != null)
                el = el.shadowRoot.activeElement;
            return el;
        },
        // The focusable control pressed in the last 5 s, if any.
        recentPressedControl: () => {
            let pointerDown = window.blazorBootstrap.modal.lastPointerDown;
            if (pointerDown == null || Date.now() - pointerDown.time >= 5000)
                return null;
            let target = pointerDown.target?.deref();
            if (target == null || !target.isConnected || typeof target.matches !== 'function')
                return null;
            return window.blazorBootstrap.modal.composedClosest(target, 'a[href], button, input, select, textarea, summary, [tabindex]:not([tabindex="-1"])');
        },
        // Where to return focus when the overlay closes, best first: the element that had focus when it began to open,
        // unless that is the page itself or inside the overlay. Safari, and Firefox on macOS, do not focus a clicked
        // button: focus stays on the page, or Safari moves it to the nearest container with tabindex="-1" (a modal or an
        // offcanvas). Then the control just pressed counts instead. When the element is inside another modal or
        // offcanvas (one opened from another), that one's own return targets follow, so focus still lands somewhere
        // sensible after the other one has closed first.
        rememberFocusReturn: (overlayEl) => {
            let modal = window.blazorBootstrap.modal;
            let isPage = (el) => el == null || el === document.body || el === document.documentElement;
            let returnEl = modal.deepActiveElement();
            let pressedEl = modal.recentPressedControl();
            if (pressedEl != null && (isPage(returnEl) || (returnEl !== pressedEl && returnEl.getAttribute('tabindex') === '-1' && modal.composedContains(returnEl, pressedEl))))
                returnEl = pressedEl;

            if (isPage(returnEl) || modal.composedContains(overlayEl, returnEl)) {
                overlayEl.bbFocusReturnEls = null;
                return;
            }

            let returnEls = [returnEl];
            let ownerEl = modal.composedClosest(returnEl, '.modal, .offcanvas');
            if (ownerEl != null && ownerEl !== overlayEl && Array.isArray(ownerEl.bbFocusReturnEls))
                returnEls.push(...ownerEl.bbFocusReturnEls.filter(el => !modal.composedContains(overlayEl, el)));
            overlayEl.bbFocusReturnEls = returnEls;
        },
        // The most recently opened Modal, Offcanvas that holds focus, or ConfirmDialog that is still open, other than
        // `exceptEl`. The page loading overlay and an Offcanvas that is closing do not count.
        topOpenOverlay: (exceptEl) => {
            let modal = window.blazorBootstrap.modal;
            let openEls = [...modal.openOverlays].filter(el => el !== exceptEl && el.isConnected && el.classList.contains('show')
                && !el.classList.contains('hiding') && !el.classList.contains('modal-page-loading') && modal.holdsFocus(el));
            let shownAt = (el) => modal.latestShow.get(el)?.timeStamp ?? el.bbOpenedAt ?? 0;
            // A ConfirmDialog is not a Bootstrap Modal, so it is not in openOverlays. One already hidden by its render
            // (display: none) while its script hide is still on the way does not count.
            document.querySelectorAll('.modal-confirmation[data-bb-open]').forEach((el) => {
                if (el !== exceptEl && el.isConnected && el.getClientRects().length > 0)
                    openEls.push(el);
            });
            return openEls.sort((a, b) => shownAt(a) - shownAt(b)).pop() ?? null;
        },
        // Whether an open overlay keeps focus inside it. Bootstrap's Offcanvas traps focus unless it allows page scrolling
        // without a backdrop (it reads its private _config, Bootstrap 5.x; if that cannot be read, it counts as holding
        // focus). A Modal always does.
        holdsFocus: (el) => {
            let config = bootstrap?.Offcanvas?.getInstance(el)?._config;
            return config == null || config.scroll !== true || !!config.backdrop;
        },
        // Return focus to the first remembered element that can take it, but only when focus was left inside the hidden
        // overlay or on the page, so focus that the app moved elsewhere stays there. An element that was removed, hidden
        // (inside a closed modal, for one) or disabled meanwhile is skipped.
        returnFocus: (overlayEl) => {
            let modal = window.blazorBootstrap.modal;
            let returnEls = overlayEl.bbFocusReturnEls;
            overlayEl.bbFocusReturnEls = null;
            if (!Array.isArray(returnEls))
                return;

            let focusedEl = modal.deepActiveElement();
            let isFocusLost = focusedEl == null || focusedEl === document.body || focusedEl === document.documentElement
                || modal.composedContains(overlayEl, focusedEl);
            if (!isFocusLost)
                return;

            // While another modal, offcanvas that holds focus or ConfirmDialog is still open (stacked overlays, which
            // Bootstrap does not support for modals), keep focus in it rather than behind it: only a remembered element
            // inside it, else the overlay itself.
            let openOverlayEl = modal.topOpenOverlay(overlayEl);
            if (openOverlayEl != null)
                returnEls = [...returnEls.filter(el => modal.composedContains(openOverlayEl, el)), openOverlayEl];

            for (let returnEl of returnEls) {
                if (!returnEl.isConnected || returnEl.disabled || returnEl.getClientRects().length === 0)
                    continue;

                returnEl.focus();
                if (modal.deepActiveElement() !== returnEl)
                    continue;

                if (modal.isPointerInput)
                    modal.quietFocusTips(returnEl);
                return;
            }
        },
        // After a pointer close, the returned focus should not open or keep open a focus-triggered tooltip or popover the
        // way a keyboard user's focus does. The focusin bubbles (and crosses shadow roots to their hosts), so this covers
        // ones on the element and on its ancestors (the Tooltip component puts its tooltip on a wrapper span), Tooltip and
        // Popover alike. One not shown has just had its focus trigger set and its show queued: clear the trigger and
        // leave, which cancels the queued show while a pointer still over it keeps its hover tooltip. One already shown
        // is hidden when only the returned focus holds it open (not hovered, not opened by a click or from code). These
        // are Bootstrap's private members (no public API); if a later
        // Bootstrap renames them, the tooltip just shows as Bootstrap's own focus return does.
        quietFocusTips: (focusedEl) => {
            for (let el = focusedEl; el != null && el !== document.body && el !== document.documentElement; el = window.blazorBootstrap.modal.composedParent(el)) {
                for (let tip of [bootstrap?.Tooltip?.getInstance(el), bootstrap?.Popover?.getInstance(el)]) {
                    if (tip?._activeTrigger == null || typeof tip._leave !== 'function')
                        continue;
                    if (tip._isShown?.()) {
                        // Only one held open by focus alone: a click-opened or code-opened tip stays as it is.
                        let trigger = tip._activeTrigger;
                        if (trigger.focus && !trigger.hover && !trigger.click)
                            tip.hide();
                    }
                    else {
                        tip._activeTrigger.focus = false;
                        tip._leave();
                    }
                }
            }
        },
        // Modals and Offcanvases that are open or opening (from Bootstrap's 'show' to 'hidden' events); the page styles
        // from before the first of them that locks the page opened; and whether any was shown since the page was last
        // fully released (so a backdrop may be left to remove).
        openOverlays: new Set(),
        latestShow: new WeakMap(),
        pageSnapshot: null,
        hasShownOverlays: false,
        isTrackingOverlays: false,
        trackOverlays: () => {
            let modal = window.blazorBootstrap.modal;
            if (modal.isTrackingOverlays)
                return;
            modal.isTrackingOverlays = true;

            let onShow = (event) => {
                if (event.defaultPrevented)
                    return;
                modal.pruneOverlays();
                // Do not snapshot a page locked by an overlay opened without these listeners.
                modal.trackOpenOverlays(event.target);
                // Snapshot the page when the first overlay that locks it opens (an Offcanvas that allows page scrolling
                // leaves it as it is, so the snapshot stays current while only those are open).
                let isPageLocked = [...modal.openOverlays].some(modal.locksPage);
                // A snapshot left from an overlay removed while nobody released the page: apply it before taking a new one.
                if (!isPageLocked && modal.pageSnapshot != null)
                    modal.releasePage();
                if (!isPageLocked && modal.pageSnapshot == null && modal.locksPage(event.target))
                    modal.pageSnapshot = modal.takePageSnapshot();
                modal.hasShownOverlays = true;
                modal.openOverlays.add(event.target);
                modal.latestShow.set(event.target, event);

                // A listener that runs after this one can still cancel the show; Bootstrap has decided once show() returns.
                queueMicrotask(() => {
                    if (!event.defaultPrevented || modal.latestShow.get(event.target) !== event)
                        return;
                    modal.openOverlays.delete(event.target);
                    modal.releasePage();
                });
            };
            let onHidden = (event) => {
                modal.openOverlays.delete(event.target);
                // Bootstrap has just restored the page to how it was when this one opened; if an earlier one was removed
                // while open, that was still locked, so finish the release now.
                modal.releasePage();
            };
            ['show.bs.modal', 'show.bs.offcanvas'].forEach((type) => document.addEventListener(type, onShow));
            ['hidden.bs.modal', 'hidden.bs.offcanvas'].forEach((type) => document.addEventListener(type, onHidden));
        },
        // Track Modals and Offcanvases that are open, opening or closing although these listeners never saw them open (opened
        // before tracking started, or by code that stopped the 'show' event), so a release does not strip them. One with no
        // Bootstrap instance (disposed, and Blazor has yet to remove it) does not count. Bootstrap's private _isShown and
        // _isTransitioning (Bootstrap 5.x) also catch one still fading in; if they cannot be read, its classes are used.
        trackOpenOverlays: (exceptEl) => {
            let modal = window.blazorBootstrap.modal;
            document.querySelectorAll('.modal, .offcanvas, .offcanvas-sm, .offcanvas-md, .offcanvas-lg, .offcanvas-xl, .offcanvas-xxl').forEach((el) => {
                if (el === exceptEl || el.classList.contains('modal-confirmation') || modal.openOverlays.has(el))
                    return;
                let instance = bootstrap?.Modal?.getInstance(el) ?? bootstrap?.Offcanvas?.getInstance(el);
                if (instance == null)
                    return;
                let isOpen = instance._isShown === true || instance._isTransitioning === true
                    || el.classList.contains('show') || el.classList.contains('showing') || el.classList.contains('hiding');
                if (isOpen)
                    modal.openOverlays.add(el);
            });
        },
        isConfirmDialogOpen: () => document.querySelector('.modal-confirmation[data-bb-open]') != null,
        // An Offcanvas that allows page scrolling (scroll option) does not lock the page. Bootstrap has no public getter
        // for the option, so this reads its private _config (Bootstrap 5.x); if that changes, every Offcanvas counts as
        // a lock again, which keeps the page locked until it closes rather than unlocking it too early.
        locksPage: (el) => bootstrap?.Offcanvas?.getInstance(el)?._config?.scroll !== true,
        pruneOverlays: () => {
            let overlays = window.blazorBootstrap.modal.openOverlays;
            overlays.forEach((el) => {
                if (!el.isConnected)
                    overlays.delete(el);
            });
        },
        takePageSnapshot: () => {
            let fixed = [...document.querySelectorAll('.fixed-top, .fixed-bottom, .is-fixed')].map((el) => [el, 'padding-right', el.style.getPropertyValue('padding-right')]);
            let sticky = [...document.querySelectorAll('.sticky-top')].map((el) => [el, 'margin-right', el.style.getPropertyValue('margin-right')]);
            let overflow = document.body.style.getPropertyValue('overflow');
            if (window.blazorBootstrap.modal.isConfirmDialogOpen() && window.blazorBootstrap.confirmDialog.pageOverflow != null)
                overflow = window.blazorBootstrap.confirmDialog.pageOverflow;
            return {
                styles: [
                    [document.body, 'overflow', overflow],
                    [document.body, 'padding-right', document.body.style.getPropertyValue('padding-right')],
                    ...fixed,
                    ...sticky
                ]
            };
        },
        // A Modal or Offcanvas removed while open (for example when the user navigates away) leaves Bootstrap's page
        // state behind: 'modal-open', a backdrop and the scroll lock. Once nothing that locks the page is open or opening
        // any more, put the page back as it was before the first overlay that locks it opened, and remove the backdrops
        // left behind.
        releasePage: () => {
            let modal = window.blazorBootstrap.modal;
            modal.pruneOverlays();
            if (!modal.hasShownOverlays)
                return;
            modal.trackOpenOverlays(null);
            if ([...modal.openOverlays].some(modal.locksPage))
                return;

            // An open ConfirmDialog (not a Bootstrap modal) locks the page itself.
            if (window.blazorBootstrap.modal.isConfirmDialogOpen())
                return;

            // Only Offcanvases that allow page scrolling may still be open. They leave the page as it was, so release it
            // now, but keep their backdrops until they close too.
            let openOffcanvases = [...modal.openOverlays];
            let snapshot = modal.pageSnapshot;
            modal.pageSnapshot = null;
            if (openOffcanvases.length === 0)
                modal.hasShownOverlays = false;

            // An open Offcanvas's backdrop is Bootstrap's private _backdrop._element (Bootstrap 5.x); if one cannot be
            // read, keep every Offcanvas backdrop until all of them have closed.
            let liveBackdrops = openOffcanvases.map((el) => bootstrap?.Offcanvas?.getInstance(el)?._backdrop);
            let removeOffcanvasBackdrops = liveBackdrops.every((backdrop) => backdrop != null);
            let keptBackdrops = new Set(liveBackdrops.map((backdrop) => backdrop?._element).filter((el) => el != null));

            document.body.classList.remove('modal-open');
            // ConfirmDialog and Preload render their own backdrops (Blazor owns those elements).
            document.querySelectorAll('.modal-backdrop:not(.modal-backdrop-confirmation):not(.modal-backdrop-page-loading)').forEach((el) => el.remove());
            if (removeOffcanvasBackdrops)
                document.querySelectorAll('.offcanvas-backdrop').forEach((el) => {
                    if (!keptBackdrops.has(el))
                        el.remove();
                });
            window.blazorBootstrap.confirmDialog.pageOverflow = null;
            snapshot?.styles.forEach(([el, property, value]) => {
                if (!el.isConnected)
                    return;
                if (value)
                    el.style.setProperty(property, value);
                else
                    el.style.removeProperty(property);
                el.removeAttribute(`data-bs-${property}`);
            });
        }
    },
    navbar: {
        // Element references by navbar id. Blazor removes the elements before dispose runs on the server, so dispose cannot look them up.
        instances: {},
        dispose: (elementId) => {
            let state = window.blazorBootstrap.navbar.instances[elementId];
            if (state == null)
                return;

            delete window.blazorBootstrap.navbar.instances[elementId];

            state.listeners.forEach(([target, type, handler]) => target.removeEventListener(type, handler));

            let menuEl = state.menuEl;
            let isOffcanvas = menuEl.classList.contains('offcanvas');
            if (!isOffcanvas && state.isExternal)
                return; // the external Collapse component owns its instance

            window.blazorBootstrap.navbar.settlePhase(state);

            let instance = isOffcanvas ? bootstrap?.Offcanvas?.getInstance(menuEl) : bootstrap?.Collapse?.getInstance(menuEl);
            if (instance == null)
                return;

            let wasShown = state.phase === 'shown' || state.phase === 'showing';
            let disposeInstance = () => {
                instance.dispose(); // an offcanvas also removes its backdrop
                if (isOffcanvas && wasShown)
                    window.blazorBootstrap.navbar.resetScrollbar();
                if (isOffcanvas) {
                    window.blazorBootstrap.modal.openOverlays.delete(menuEl);
                    setTimeout(() => window.blazorBootstrap.modal.releasePage(), 0);
                }
            };

            // Bootstrap finishes a transition in a queued callback that reads the instance; disposing first makes that callback throw.
            // Bootstrap still runs the callback on a removed element (its transition-end fallback timer), so wait for it.
            if (state.phase === 'showing' || state.phase === 'hiding') {
                let suffix = isOffcanvas ? 'offcanvas' : 'collapse';
                let done = false;
                let finish = (event) => {
                    if (done || (event != null && event.target !== menuEl))
                        return;
                    done = true;
                    menuEl.removeEventListener(`shown.bs.${suffix}`, finish);
                    menuEl.removeEventListener(`hidden.bs.${suffix}`, finish);
                    disposeInstance();
                };
                menuEl.addEventListener(`shown.bs.${suffix}`, finish);
                menuEl.addEventListener(`hidden.bs.${suffix}`, finish);
                setTimeout(() => finish(), 1000); // safety net if no event arrives
                return;
            }

            disposeInstance();
        },
        settlePhase: (state) => {
            // The phase follows Bootstrap's 'show' / 'hide' events, which fire before Bootstrap checks whether a listener cancelled the
            // change. A 'showing' or 'hiding' phase counts only while the page shows that transition (a collapse's 'collapsing', an
            // offcanvas's 'showing' / 'hiding'); otherwise it is taken from the menu's 'show' class.
            if (state.phase !== 'showing' && state.phase !== 'hiding')
                return;

            let classList = state.menuEl.classList;
            let isTransitioning = classList.contains('offcanvas')
                ? classList.contains('showing') || classList.contains('hiding')
                : classList.contains('collapsing');
            if (!isTransitioning) {
                state.phase = classList.contains('show') ? 'shown' : 'hidden';
                state.hideWhenShown = false;
            }
        },
        getInstance: (menuEl) => {
            if (menuEl.classList.contains('offcanvas'))
                return bootstrap?.Offcanvas?.getOrCreateInstance(menuEl);

            return bootstrap?.Collapse?.getOrCreateInstance(menuEl, { toggle: false });
        },
        hide: (elementId) => {
            let state = window.blazorBootstrap.navbar.instances[elementId];
            if (state == null)
                return;

            // Bootstrap ignores hide() while the menu is still opening, so hide it once it has opened.
            window.blazorBootstrap.navbar.settlePhase(state);
            if (state.phase === 'showing')
                state.hideWhenShown = true;
            else if (state.phase === 'shown')
                window.blazorBootstrap.navbar.getInstance(state.menuEl)?.hide();
        },
        initialize: (elementId, menuId, isExternal) => {
            // Also called again when the menu or toggler element was replaced.
            let navbarEl = document.getElementById(elementId);
            let menuEl = document.getElementById(menuId);
            let previous = window.blazorBootstrap.navbar.instances[elementId];
            if (previous != null)
                window.blazorBootstrap.navbar.settlePhase(previous);
            // An open (or closing) offcanvas whose element stays (only the toggler changed) keeps its Bootstrap instance, so it stays open,
            // still closes, and finishes a running close itself. Everything else is re-created, so Bootstrap picks up the new toggler
            // (Collapse records its togglers when it is created).
            let keepsMenu = previous != null && previous.menuEl === menuEl && previous.isExternal === isExternal
                && menuEl.classList.contains('offcanvas') && previous.phase !== 'hidden';
            if (keepsMenu) {
                delete window.blazorBootstrap.navbar.instances[elementId];
                previous.listeners.forEach(([target, type, handler]) => target.removeEventListener(type, handler));
            }
            else
                window.blazorBootstrap.navbar.dispose(elementId);

            if (navbarEl == null || menuEl == null)
                return;

            let isOffcanvas = menuEl.classList.contains('offcanvas');
            let togglerEl = navbarEl.querySelector('.navbar-toggler');
            // The same menu element carries its phase over, so a menu that is still opening (a collapse has 'collapsing', not 'show',
            // until it has opened) is not taken for a closed one.
            let sameMenu = previous != null && previous.menuEl === menuEl;
            let state = {
                menuEl: menuEl,
                togglerEl: togglerEl,
                isExternal: isExternal,
                listeners: [],
                phase: sameMenu ? previous.phase : menuEl.classList.contains('show') ? 'shown' : 'hidden',
                hideWhenShown: sameMenu ? previous.hideWhenShown : false
            };
            let listen = (target, type, handler) => {
                target.addEventListener(type, handler);
                state.listeners.push([target, type, handler]);
            };
            // The toggler is new, or rendered with aria-expanded="false": show the menu's current state.
            if (togglerEl != null) {
                let isOpen = state.phase === 'showing' || state.phase === 'shown';
                togglerEl.setAttribute('aria-expanded', isOpen ? 'true' : 'false');
                if (!isOffcanvas)
                    togglerEl.classList.toggle('collapsed', !isOpen);
            }
            if (keepsMenu && togglerEl != null) {
                // Bootstrap returns focus to the toggler that opened the panel, which is gone; return it to the new toggler instead.
                let returnFocus = (event) => {
                    if (event.target !== menuEl)
                        return;
                    menuEl.removeEventListener('hidden.bs.offcanvas', returnFocus);
                    if (document.activeElement == null || document.activeElement === document.body || menuEl.contains(document.activeElement))
                        togglerEl.focus();
                };
                listen(menuEl, 'hidden.bs.offcanvas', returnFocus);
            }

            // Track the transition phase: dispose and hide must not act on Bootstrap mid-transition.
            let suffix = isOffcanvas ? 'offcanvas' : 'collapse';
            let onPhase = (phase) => (event) => {
                if (event.target !== menuEl)
                    return; // a nested collapse inside the menu
                state.phase = phase;
                if (phase === 'shown' && state.hideWhenShown) {
                    state.hideWhenShown = false;
                    window.blazorBootstrap.navbar.getInstance(menuEl)?.hide();
                }
                else if (phase !== 'shown')
                    state.hideWhenShown = false;
            };
            listen(menuEl, `show.bs.${suffix}`, onPhase('showing'));
            listen(menuEl, `shown.bs.${suffix}`, onPhase('shown'));
            listen(menuEl, `hide.bs.${suffix}`, onPhase('hiding'));
            listen(menuEl, `hidden.bs.${suffix}`, onPhase('hidden'));

            if (isOffcanvas && togglerEl != null) {
                // Bootstrap tracks aria-expanded for collapse togglers only.
                listen(menuEl, 'show.bs.offcanvas', () => togglerEl.setAttribute('aria-expanded', 'true'));
                listen(menuEl, 'hidden.bs.offcanvas', () => togglerEl.setAttribute('aria-expanded', 'false'));
            }
            else if (togglerEl != null) {
                // Bootstrap updates the togglers a Collapse found when it was created. An external Collapse keeps its instance across a
                // toggler change, and a re-created one may still be finishing on the old instance, so keep this toggler in step too (for
                // a navbar's own collapse this repeats what Bootstrap sets). 'shown' and 'hidden' fire only for a change that went ahead.
                let sync = (isOpen) => (event) => {
                    if (event.target !== menuEl)
                        return;
                    togglerEl.setAttribute('aria-expanded', isOpen ? 'true' : 'false');
                    togglerEl.classList.toggle('collapsed', !isOpen);
                };
                listen(menuEl, 'shown.bs.collapse', sync(true));
                listen(menuEl, 'hidden.bs.collapse', sync(false));
            }

            if (isExternal) {
                // Move focus into external content when it opens.
                listen(menuEl, 'shown.bs.collapse', (event) => {
                    if (event.target !== menuEl)
                        return;

                    let focusableEl = menuEl.querySelector('a[href], button:not([disabled]), input:not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])');
                    if (focusableEl == null) {
                        menuEl.setAttribute('tabindex', '-1');
                        focusableEl = menuEl;
                    }
                    focusableEl.focus();
                });
            }

            window.blazorBootstrap.navbar.instances[elementId] = state;
        },
        isCollapsed: (state) => {
            // The menu is collapsed only while the toggler is visible; above the expand breakpoint there is nothing to show or hide.
            return state.togglerEl != null && window.getComputedStyle(state.togglerEl).display !== 'none';
        },
        resetScrollbar: () => {
            // Undo Bootstrap's ScrollBarHelper when an open offcanvas is disposed before its hide transition completes.
            let reset = (el, property) => {
                let value = el.getAttribute(`data-bs-${property}`);
                if (value == null)
                    el.style.removeProperty(property);
                else {
                    el.style.setProperty(property, value);
                    el.removeAttribute(`data-bs-${property}`);
                }
            };
            reset(document.body, 'overflow');
            reset(document.body, 'padding-right');
            document.querySelectorAll('.fixed-top, .fixed-bottom, .is-fixed').forEach((el) => reset(el, 'padding-right'));
            document.querySelectorAll('.sticky-top').forEach((el) => reset(el, 'margin-right'));
        },
        show: (elementId) => {
            let state = window.blazorBootstrap.navbar.instances[elementId];
            if (state == null || !window.blazorBootstrap.navbar.isCollapsed(state))
                return;

            window.blazorBootstrap.navbar.getInstance(state.menuEl)?.show();
        },
        toggle: (elementId) => {
            let state = window.blazorBootstrap.navbar.instances[elementId];
            if (state == null || !window.blazorBootstrap.navbar.isCollapsed(state))
                return;

            window.blazorBootstrap.navbar.getInstance(state.menuEl)?.toggle();
        }
    },
    numberInput: {
        initialize: (elementId, isFloat, allowNegativeNumbers, numberDecimalSeparator) => {
            let numberEl = document.getElementById(elementId);

            numberEl?.addEventListener('keydown', function (event) {
                let invalidChars = ["e", "E", "+"];
                if (!isFloat) {
                    invalidChars.push("."); // restrict '.' for integer types
                    invalidChars.push(numberDecimalSeparator); // restrict ',' for specific culture
                }

                if (!allowNegativeNumbers) {
                    invalidChars.push("-"); // restrict '-'
                }

                if (invalidChars.includes(event.key))
                    event.preventDefault();
            });

            numberEl?.addEventListener('beforeinput', function (event) {
                if (event.inputType === 'insertFromPaste' || event.inputType === 'insertFromDrop') {

                    if (!allowNegativeNumbers) {
                        // restrict 'e', 'E', '+', '-'
                        if (isFloat && /[\e\E\+\-]/gi.test(event.data)) {
                            event.preventDefault();
                        }
                        // restrict 'e', 'E', '.', '+', '-'
                        else if (!isFloat && /[\e\E\.\+\-]/gi.test(event.data)) {
                            event.preventDefault();
                        }
                    }
                    // restrict 'e', 'E', '+'
                    else if (isFloat && /[\e\E\+]/gi.test(event.data)) {
                        event.preventDefault();
                    }
                    // restrict 'e', 'E', '.', '+'
                    else if (!isFloat && /[\e\E\.\+]/gi.test(event.data)) {
                        event.preventDefault();
                    }

                }
            });
        },
        setValue: (elementId, value) => {
            document.getElementById(elementId).value = value;
        }
    },
    offcanvas: {
        initialize: (elementId, useStaticBackdrop, closeOnEscape, isScrollable, dotNetHelper) => {
            let offcanvasEl = document.getElementById(elementId);
            if (offcanvasEl == null)
                return;

            window.blazorBootstrap.modal.trackOverlays();
            window.blazorBootstrap.modal.trackInput();
            // Registered first, like the modal's, so an OnHidden handler that moves focus wins.
            window.blazorBootstrap.modal.watchFocusReturn(offcanvasEl, 'offcanvas');

            offcanvasEl.addEventListener('show.bs.offcanvas', function () {
                dotNetHelper.invokeMethodAsync('bsShowOffcanvas');
            });
            offcanvasEl.addEventListener('shown.bs.offcanvas', function () {
                dotNetHelper.invokeMethodAsync('bsShownOffcanvas');
            });
            offcanvasEl.addEventListener('hide.bs.offcanvas', function () {
                dotNetHelper.invokeMethodAsync('bsHideOffcanvas');
            });
            offcanvasEl.addEventListener('hidden.bs.offcanvas', function () {
                dotNetHelper.invokeMethodAsync('bsHiddenOffcanvas');
            });

            let options = { backdrop: useStaticBackdrop ? 'static' : true, keyboard: closeOnEscape, scroll: isScrollable };
            bootstrap?.Offcanvas?.getOrCreateInstance(offcanvasEl, options);
        },
        show: (elementId) => {
            let offcanvasEl = document.getElementById(elementId);
            if (offcanvasEl != null)
                bootstrap?.Offcanvas?.getOrCreateInstance(offcanvasEl)?.show();
        },
        hide: (elementId) => {
            let offcanvasEl = document.getElementById(elementId);
            if (offcanvasEl != null)
                bootstrap?.Offcanvas?.getOrCreateInstance(offcanvasEl)?.hide();
        },
        dispose: (elementId) => {
            let offcanvasEl = document.getElementById(elementId);
            if (offcanvasEl != null) {
                offcanvasEl.bbFocusReturnEls = null;
                bootstrap?.Offcanvas?.getOrCreateInstance(offcanvasEl)?.dispose();
                // Not open any more, even while Blazor has yet to remove the element (see modal.dispose).
                window.blazorBootstrap.modal.openOverlays.delete(offcanvasEl);
            }

            setTimeout(() => window.blazorBootstrap.modal.releasePage(), 0);
        }
    },
    popover: {
        // State by popover id. Blazor removes the elements before dispose runs on the server, so dispose cannot look them up.
        instances: {},
        // Ids of open popovers, in the order they opened. Escape closes only the last one (nested popovers close one at a time).
        openOrder: [],
        dispose: (elementId) => {
            let state = window.blazorBootstrap.popover.instances[elementId];
            if (state == null)
                return;

            delete window.blazorBootstrap.popover.instances[elementId];
            window.blazorBootstrap.popover.setOpen(elementId, false);

            state.resizeObserver?.disconnect();
            state.mutationObserver?.disconnect();
            state.listeners.forEach(([target, type, handler, capture]) => target.removeEventListener(type, handler, capture));

            // Move the Blazor-owned elements home first: dispose removes the open popover, and the elements must not go with it.
            state.restore();

            state.triggerEl.removeAttribute('aria-expanded');
            if (state.isWrapperTrigger) {
                state.triggerEl.removeAttribute('tabindex');
                state.triggerEl.removeAttribute('role');
            }

            let popover = bootstrap?.Popover?.getInstance(state.triggerEl);
            if (popover == null)
                return;

            // Bootstrap finishes a fade in a callback queued on the popover element, and that callback reads the instance, so disposing
            // mid-fade makes it throw. Bootstrap runs the callback on 'transitionend'; dispatching one finishes the fade now.
            if (state.phase === 'showing' || state.phase === 'hiding')
                popover.tip?.dispatchEvent(new Event('transitionend'));

            popover.dispose();
        },
        findTrigger: (hostEl) => {
            // The first interactive element inside the host. With none, or a disabled one (which cannot take focus or pointer events),
            // the host itself is the trigger, as Bootstrap recommends for disabled elements.
            let el = hostEl.querySelector('a[href], button, input:not([type="hidden"]), select, textarea, [tabindex]:not([tabindex="-1"]), [role="button"]');
            return el == null || el.matches(':disabled, .disabled, [aria-disabled="true"]') ? hostEl : el;
        },
        finishFade: (elementId) => {
            // A show or hide started during the other's fade is undone when that fade completes (Bootstrap resets its hover tracking
            // in the completion callback). Bootstrap completes a fade on 'transitionend', so dispatch one to finish it now.
            let state = window.blazorBootstrap.popover.instances[elementId];
            if (state?.phase === 'showing' || state?.phase === 'hiding')
                window.blazorBootstrap.popover.getInstance(elementId)?.tip?.dispatchEvent(new Event('transitionend'));
        },
        getInstance: (elementId) => {
            let state = window.blazorBootstrap.popover.instances[elementId];
            return state == null ? null : bootstrap?.Popover?.getInstance(state.triggerEl);
        },
        hide: (elementId) => {
            let state = window.blazorBootstrap.popover.instances[elementId];
            if (state == null)
                return;

            window.blazorBootstrap.popover.finishFade(elementId);
            window.blazorBootstrap.popover.getInstance(elementId)?.hide();
        },
        hideNow: (elementId) => {
            // Hide without waiting for the fade (also one already running), so OnHiding / OnHidden reach .NET and Bootstrap removes
            // aria-describedby before the instance goes away.
            let state = window.blazorBootstrap.popover.instances[elementId];
            if (state?.phase === 'showing' || state?.phase === 'shown')
                window.blazorBootstrap.popover.hide(elementId);
            window.blazorBootstrap.popover.finishFade(elementId);
        },
        initialize: (elementId, options, dotNetHelper) => {
            // Also called again when an option or the trigger changes: close an open popover with its events, then drop the old instance.
            window.blazorBootstrap.popover.hideNow(elementId);
            window.blazorBootstrap.popover.dispose(elementId);

            let hostEl = document.getElementById(elementId);
            let homeEl = document.getElementById(`${elementId}-home`);
            if (hostEl == null || homeEl == null)
                return;

            let triggerEl = window.blazorBootstrap.popover.findTrigger(hostEl);
            let isWrapperTrigger = triggerEl === hostEl;
            // Hover and Focus popovers close when focus leaves the trigger, so they are for content that is read, not used.
            let isHoverOrFocus = /focus|hover/.test(options.trigger);

            let titleEl = homeEl.querySelector(':scope > [data-bb-popover-title]');
            let contentEl = homeEl.querySelector(':scope > [data-bb-popover-content]');

            let state = {
                autoClose: options.autoClose,
                dotNetHelper: dotNetHelper,
                enabled: options.enabled,
                hasContent: options.hasContent,
                hasTitle: options.hasTitle,
                isWrapperTrigger: isWrapperTrigger,
                listeners: [],
                mutationObserver: null,
                openedByKeyboard: false,
                options: options,
                phase: 'hidden', // showing, shown, hiding, or hidden
                resizeObserver: null,
                restoreFocus: false,
                triggerEl: triggerEl
            };
            state.restore = () => {
                // Keep the home order (title, then content), so Blazor finds its elements where it left them.
                if (titleEl.parentElement !== homeEl)
                    homeEl.insertBefore(titleEl, homeEl.firstChild);
                if (contentEl.parentElement !== homeEl)
                    homeEl.appendChild(contentEl);
            };

            // Bootstrap decides whether there is anything to show from these, so a title or content that appears or disappears
            // later needs no re-creation.
            let config = {
                // html: true makes Bootstrap append the elements themselves instead of copying their text.
                // No HTML string is ever passed, so the sanitizer (left at its default) has nothing to process.
                html: true,
                title: () => state.hasTitle ? titleEl : '',
                content: () => state.hasContent ? contentEl : '',
                placement: options.placement,
                trigger: options.trigger,
                delay: { show: options.showDelay, hide: options.hideDelay },
                animation: options.animation
            };
            if (options.fallbackPlacements?.length)
                config.fallbackPlacements = options.fallbackPlacements;
            if (options.offset)
                config.offset = options.offset;
            if (options.container)
                config.container = options.container;
            if (options.customClass)
                config.customClass = options.customClass;

            // Create the instance before anything is attached, so an invalid option (for example a Container that matches nothing)
            // leaves nothing behind and no error reaches .NET.
            let popover;
            try {
                popover = bootstrap?.Popover?.getOrCreateInstance(triggerEl, config);
            }
            catch (error) {
                console.warn(`Blazor Bootstrap: popover '${elementId}' was not created.`, error);
                return;
            }
            if (popover == null)
                return;

            // A wrapper takes focus only when focus or a key opens the popover (Click, Focus); Hover-only and Manual popovers get no tab stop.
            if (isWrapperTrigger && /click|focus/.test(options.trigger)) {
                hostEl.setAttribute('tabindex', '0');
                if (/click/.test(options.trigger))
                    hostEl.setAttribute('role', 'button');
            }
            triggerEl.setAttribute('aria-expanded', 'false');

            let listen = (target, type, handler, capture = false) => {
                target.addEventListener(type, handler, capture);
                state.listeners.push([target, type, handler, capture]);
            };
            // A lost Server connection rejects the .NET calls; the popover keeps working, so the rejection is ignored.
            let notify = (method) => dotNetHelper.invokeMethodAsync(method).catch(() => { });
            let instance = () => bootstrap?.Popover?.getInstance(triggerEl);
            let tip = () => instance()?.tip ?? null;
            let isOpen = () => state.phase === 'showing' || state.phase === 'shown';
            let focusableSelector = 'a[href], button:not([disabled]), input:not([disabled]):not([type="hidden"]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])';

            state.syncTip = () => {
                // Put the title and content into the open popover, or take them out, when they appear or disappear while it is open.
                let tipEl = tip();
                if (tipEl == null)
                    return;

                let headerEl = tipEl.querySelector(':scope > .popover-header');
                if (state.hasTitle && headerEl == null) {
                    headerEl = document.createElement('h3');
                    headerEl.className = 'popover-header';
                    tipEl.insertBefore(headerEl, tipEl.querySelector(':scope > .popover-body'));
                }
                if (state.hasTitle && titleEl.parentElement !== headerEl)
                    headerEl.appendChild(titleEl);
                else if (!state.hasTitle && headerEl != null) {
                    homeEl.insertBefore(titleEl, homeEl.firstChild);
                    headerEl.remove();
                }

                let bodyEl = tipEl.querySelector(':scope > .popover-body');
                if (state.hasContent && bodyEl == null) {
                    bodyEl = document.createElement('div');
                    bodyEl.className = 'popover-body';
                    tipEl.appendChild(bodyEl);
                }
                if (state.hasContent && contentEl.parentElement !== bodyEl)
                    bodyEl.appendChild(contentEl);
                else if (!state.hasContent && bodyEl != null) {
                    homeEl.appendChild(contentEl);
                    bodyEl.remove();
                }
            };

            listen(triggerEl, 'show.bs.popover', () => {
                // Bootstrap's own trigger can show during a hide fade; it then replaces the popover element while the old one's hide
                // completion is still queued, to run later on a changed or disposed instance. Finish the old fade first.
                if (state.phase === 'hiding')
                    tip()?.dispatchEvent(new Event('transitionend'));
                window.blazorBootstrap.popover.setOpen(elementId, true);
                state.phase = 'showing';
                triggerEl.setAttribute('aria-expanded', 'true');
                notify('bsShow');
            });
            listen(triggerEl, 'inserted.bs.popover', () => notify('bsInserted'));
            listen(triggerEl, 'shown.bs.popover', () => {
                if (state.phase === 'showing') // not when a hide already started during the fade
                    state.phase = 'shown';
                // Opened by keyboard: move focus to the first interactive element in the content, if any.
                if (state.openedByKeyboard && !isHoverOrFocus)
                    tip()?.querySelector(focusableSelector)?.focus();
                state.openedByKeyboard = false;
                notify('bsShown');
            });
            listen(triggerEl, 'hide.bs.popover', () => {
                state.phase = 'hiding';
                window.blazorBootstrap.popover.setOpen(elementId, false); // a closing popover no longer takes Escape
                // Return focus to the trigger only when it was in the content; a Focus trigger would open again on focus.
                state.restoreFocus = !isHoverOrFocus && (tip()?.contains(document.activeElement) ?? false);
                triggerEl.setAttribute('aria-expanded', 'false');
                notify('bsHide');
            });
            listen(triggerEl, 'hidden.bs.popover', () => {
                state.phase = 'hidden';
                window.blazorBootstrap.popover.setOpen(elementId, false);
                // Bootstrap removes the popover element when it hides (and before each show); bring the elements home each time.
                state.restore();
                if (state.restoreFocus)
                    triggerEl.focus();
                state.restoreFocus = false;
                notify('bsHidden');
            });

            listen(triggerEl, 'keydown', (event) => {
                if (event.key !== 'Enter' && event.key !== ' ')
                    return;

                state.openedByKeyboard = true;
                // A wrapper is a span: Enter and Space do not click it, so do it for the Click trigger.
                if (isWrapperTrigger && event.target === hostEl && /click/.test(options.trigger)) {
                    event.preventDefault();
                    hostEl.click();
                }
            });
            listen(triggerEl, 'pointerdown', () => state.openedByKeyboard = false);

            // AutoClose: close on a click outside the popover and its trigger, and when focus leaves the content.
            listen(document, 'click', (event) => {
                if (!state.autoClose || !isOpen())
                    return;
                if (triggerEl.contains(event.target) || tip()?.contains(event.target))
                    return;
                instance()?.hide();
            }, true);

            // Escape closes the popover first. Hover and Focus popovers always close on Escape (WCAG 1.4.13); others when AutoClose is on.
            // Of the open popovers that close on Escape, only the last opened handles it; a key another handler already took
            // (defaultPrevented) is left alone.
            state.closesOnEscape = () => isOpen() && (state.autoClose || isHoverOrFocus);
            let handleEscape = (event) => {
                if (event.key !== 'Escape' || event.defaultPrevented || !state.closesOnEscape())
                    return false;

                let lastCloser = [...window.blazorBootstrap.popover.openOrder].reverse().find((id) => window.blazorBootstrap.popover.instances[id]?.closesOnEscape?.() ?? false);
                if (lastCloser !== elementId)
                    return false;

                let tipEl = tip();
                if (tipEl?.querySelector('.dropdown-menu.show'))
                    return false; // Bootstrap's dropdown closes its open menu on the same key, at the document

                let focusWasInside = (tipEl?.contains(document.activeElement) ?? false) || triggerEl.contains(document.activeElement);
                event.preventDefault(); // marks the key as handled
                // Stop it here so a surrounding modal or offcanvas does not close on the same key.
                if (triggerEl.closest('.modal, .offcanvas') || tipEl?.closest('.modal, .offcanvas'))
                    event.stopPropagation();
                window.blazorBootstrap.popover.hide(elementId);
                if (focusWasInside && !isHoverOrFocus)
                    state.restoreFocus = true;
                return true;
            };
            // Focus outside the content: handle Escape in the capture phase, before a surrounding modal or offcanvas sees it.
            listen(document, 'keydown', (event) => {
                if (!(tip()?.contains(event.target) ?? false))
                    handleEscape(event);
            }, true);
            // Focus inside the content: let its own controls (a menu, a combobox) handle Escape first; the popover gets it as it bubbles
            // out of the content, before any modal around it. The popover element is new on every show.
            listen(triggerEl, 'inserted.bs.popover', () => tip()?.addEventListener('keydown', handleEscape));

            // Keep the tab order next to the trigger. The popover is added at the end of the page (or its container), so the browser would
            // skip its content and later move focus from it to unrelated elements. Instead: Tab from the trigger enters the open content,
            // Shift+Tab from its first element goes back to the trigger, and Tab from its last element goes to the element after the
            // trigger, closing the popover when AutoClose is on. Not for Hover and Focus popovers, which close when focus leaves the trigger.
            let isFocusable = (el) => !el.closest('[inert]') && el.getClientRects().length > 0;
            listen(document, 'keydown', (event) => {
                let tipEl = tip();
                if (event.key !== 'Tab' || isHoverOrFocus || !isOpen() || tipEl == null)
                    return;

                let inside = [...tipEl.querySelectorAll(focusableSelector)].filter(isFocusable);
                if (inside.length === 0)
                    return;

                if (!event.shiftKey && document.activeElement === triggerEl) {
                    event.preventDefault();
                    inside[0].focus();
                    return;
                }

                if (!tipEl.contains(document.activeElement))
                    return;

                if (event.shiftKey && document.activeElement === inside[0]) {
                    event.preventDefault();
                    triggerEl.focus();
                }
                else if (!event.shiftKey && document.activeElement === inside[inside.length - 1]) {
                    event.preventDefault();
                    let outside = [...document.querySelectorAll(focusableSelector)].filter((el) => !tipEl.contains(el) && isFocusable(el));
                    let triggerIndex = outside.indexOf(triggerEl);
                    let next = triggerIndex >= 0 ? (outside[triggerIndex + 1] ?? triggerEl) : triggerEl;
                    next.focus();
                    if (state.autoClose)
                        instance()?.hide();
                }
            });
            listen(document, 'focusin', (event) => {
                if (!state.autoClose || !isOpen())
                    return;
                if (triggerEl.contains(event.target) || tip()?.contains(event.target))
                    return;
                // Only when focus moves out of the content; the Focus trigger already closes when the trigger loses focus.
                if (tip()?.contains(event.relatedTarget))
                    instance()?.hide();
            });

            // Reposition when the Blazor-owned content changes size while open.
            if (typeof ResizeObserver !== 'undefined') {
                state.resizeObserver = new ResizeObserver(() => instance()?.update());
                state.resizeObserver.observe(titleEl);
                state.resizeObserver.observe(contentEl);
            }

            // Re-attach when the trigger changes: another first element, or a control that became disabled or enabled. An open popover
            // closes first (initialize does it, with its events), and the new instance takes the live settings, not the ones from the last
            // .NET initialize.
            if (typeof MutationObserver !== 'undefined') {
                state.mutationObserver = new MutationObserver(() => {
                    if (window.blazorBootstrap.popover.instances[elementId] !== state || window.blazorBootstrap.popover.findTrigger(hostEl) === state.triggerEl)
                        return;

                    let liveOptions = { ...state.options, autoClose: state.autoClose, enabled: state.enabled, hasContent: state.hasContent, hasTitle: state.hasTitle };
                    window.blazorBootstrap.popover.initialize(elementId, liveOptions, state.dotNetHelper);
                });
                // The attributes findTrigger reads.
                state.mutationObserver.observe(hostEl, { childList: true, subtree: true, attributes: true, attributeFilter: ['disabled', 'class', 'href', 'aria-disabled', 'tabindex', 'role', 'type'] });
            }

            if (!options.enabled)
                popover.disable();

            window.blazorBootstrap.popover.instances[elementId] = state;
        },
        setOpen: (elementId, isOpen) => {
            let openOrder = window.blazorBootstrap.popover.openOrder;
            let index = openOrder.indexOf(elementId);
            if (index >= 0)
                openOrder.splice(index, 1);
            if (isOpen)
                openOrder.push(elementId);
        },
        setAutoClose: (elementId, autoClose) => {
            let state = window.blazorBootstrap.popover.instances[elementId];
            if (state != null)
                state.autoClose = autoClose;
        },
        setContent: (elementId, hasTitle, hasContent) => {
            // The title or content appeared or disappeared: update the open popover in place.
            let state = window.blazorBootstrap.popover.instances[elementId];
            if (state == null)
                return;

            state.hasTitle = hasTitle;
            state.hasContent = hasContent;
            if (state.phase !== 'showing' && state.phase !== 'shown')
                return;

            if (!hasTitle && !hasContent) {
                window.blazorBootstrap.popover.hide(elementId); // Bootstrap never shows an empty popover
                return;
            }

            state.syncTip();
            window.blazorBootstrap.popover.getInstance(elementId)?.update();
        },
        setEnabled: (elementId, enabled) => {
            let state = window.blazorBootstrap.popover.instances[elementId];
            if (state != null)
                state.enabled = enabled;

            let popover = window.blazorBootstrap.popover.getInstance(elementId);
            if (popover == null)
                return;

            if (enabled)
                popover.enable();
            else {
                popover.hide();
                popover.disable();
            }
        },
        show: (elementId) => {
            let state = window.blazorBootstrap.popover.instances[elementId];
            if (state == null)
                return;

            window.blazorBootstrap.popover.finishFade(elementId);
            if (state.phase !== 'shown') // Bootstrap would re-create an open popover
                window.blazorBootstrap.popover.getInstance(elementId)?.show();
        },
        toggle: (elementId) => {
            let state = window.blazorBootstrap.popover.instances[elementId];
            if (state == null)
                return;

            if (state.phase === 'showing' || state.phase === 'shown')
                window.blazorBootstrap.popover.hide(elementId);
            else
                window.blazorBootstrap.popover.show(elementId);
        },
        update: (elementId) => window.blazorBootstrap.popover.getInstance(elementId)?.update()
    },
    preload: {
        // One entry per shown preload root: { inertElements, focusedElement, timeoutId }.
        instances: new Map(),
        // Blazor's reconnect and error UI must stay usable if the connection drops while the overlay is shown.
        keepReachableSelector: 'script, template, .modal-page-loading, #components-reconnect-modal, #blazor-error-ui',
        getStatusElement: (preloadEl) => preloadEl?.querySelector(':scope > [role="status"]'),
        hide: (elementId) => {
            let state = window.blazorBootstrap.preload.instances.get(elementId);
            if (state == null)
                return;

            window.blazorBootstrap.preload.instances.delete(elementId);
            clearTimeout(state.timeoutId);

            let preloadEl = document.getElementById(elementId);
            let statusEl = window.blazorBootstrap.preload.getStatusElement(preloadEl);
            if (statusEl != null)
                statusEl.textContent = '';

            state.inertElements.forEach((el) => el.inert = false);

            // Return focus only when it was lost to the inert page or left inside the hidden overlay, never when it moved on.
            let activeEl = document.activeElement;
            let focusIsLost = activeEl == null || activeEl === document.body || (preloadEl?.contains(activeEl) ?? false);
            if (focusIsLost && state.focusedElement?.isConnected)
                state.focusedElement.focus({ preventScroll: true });
        },
        // Status messages (WCAG 2.2 SC 4.1.3): the text goes into a status region that is already rendered, so it is announced
        // without moving focus. Without text, the overlay's custom content supplies the words.
        setStatusText: (preloadEl, text) => {
            let statusEl = window.blazorBootstrap.preload.getStatusElement(preloadEl);
            if (statusEl == null)
                return;

            let bodyEl = preloadEl.querySelector('.modal-body');
            statusEl.textContent = text ?? (bodyEl?.textContent ?? '').replace(/\s+/g, ' ').trim();
        },
        show: (elementId, text) => {
            let preloadEl = document.getElementById(elementId);
            if (preloadEl == null)
                return;

            window.blazorBootstrap.preload.hide(elementId);

            let focusedEl = document.activeElement;
            let state = {
                inertElements: [],
                focusedElement: focusedEl != null && focusedEl !== document.body ? focusedEl : null,
                timeoutId: 0
            };

            // Keyboard and assistive technology users can't reach the page behind the overlay, as mouse users can't.
            for (let el = preloadEl; el.parentElement != null && el !== document.body; el = el.parentElement) {
                for (let siblingEl of el.parentElement.children) {
                    if (siblingEl === el || siblingEl.inert || siblingEl.matches(window.blazorBootstrap.preload.keepReachableSelector))
                        continue;

                    siblingEl.inert = true;
                    state.inertElements.push(siblingEl);
                }
            }

            // Wait until the shown region is in the accessibility tree; screen readers skip text added together with the region.
            state.timeoutId = setTimeout(() => window.blazorBootstrap.preload.setStatusText(preloadEl, text), 100);
            window.blazorBootstrap.preload.instances.set(elementId, state);
        },
        update: (elementId, text) => {
            let state = window.blazorBootstrap.preload.instances.get(elementId);
            if (state == null)
                return;

            clearTimeout(state.timeoutId);
            window.blazorBootstrap.preload.setStatusText(document.getElementById(elementId), text);
        }
    },
    radioInput: {
        isChanging: false,
        initialize: (elementId, elementName, dotNetHelper) => {
            let radioEl = document.getElementById(elementId);
            if (radioEl == null)
                return;

            radioEl.addEventListener('change', function () {
                try {
                    dotNetHelper.invokeMethodAsync('OnChangeJS', radioEl.checked);

                    let radioEls = document.getElementsByName(elementName) ?? [];
                    radioEls.forEach((el, index) => {

                        if (window.blazorBootstrap.radioInput.isChanging)
                            return;

                        if (el.id !== radioEl.id) {
                            window.blazorBootstrap.radioInput.isChanging = true;
                            el.checked = false;
                            el.dispatchEvent(new Event('change'));
                        }
                    });
                }
                finally {
                    window.blazorBootstrap.radioInput.isChanging = false;
                }
            });
        }
    },
    rangeInput: {
        initialize: (elementId, dotNetHelper) => {
            let rangeEl = document.getElementById(elementId);
            if (rangeEl == null)
                return;

            rangeEl.addEventListener("input", (event) => {
                dotNetHelper.invokeMethodAsync('bsOnInput', event.target.value);
            });
        }
    },
    scriptLoader: {
        initialize: (elementId, async, defer, scriptId, source, type, dotNetHelper) => {
            let scriptLoaderEl = document.getElementById(elementId);

            if (source.length === 0) {
                console.error(`Invalid src url.`);
                return;
            }

            let existingScriptEl = scriptId == null ? null : document.getElementById(scriptId);

            if (existingScriptEl?.tagName === 'SCRIPT') {
                if (existingScriptEl.dataset.blazorBootstrapScriptLoaderStatus === 'loaded') {
                    dotNetHelper.invokeMethodAsync('OnLoadJS');
                    return;
                }

                if (existingScriptEl.dataset.blazorBootstrapScriptLoaderStatus === 'error') {
                    dotNetHelper.invokeMethodAsync('OnErrorJS', `An error occurred while loading the script: ${source}`);
                    return;
                }

                existingScriptEl.addEventListener("error", (event) => {
                    dotNetHelper.invokeMethodAsync('OnErrorJS', `An error occurred while loading the script: ${source}`);
                }, { once: true });

                existingScriptEl.addEventListener("load", (event) => {
                    dotNetHelper.invokeMethodAsync('OnLoadJS');
                }, { once: true });

                return;
            }

            let scriptEl = document.createElement('script');

            scriptEl.async = async;

            scriptEl.defer = defer;

            if (scriptId != null)
                scriptEl.id = scriptId;

            if (source != null)
                scriptEl.src = source;

            if (type != null)
                scriptEl.type = type;

            scriptEl.addEventListener("error", (event) => {
                scriptEl.dataset.blazorBootstrapScriptLoaderStatus = 'error';
                dotNetHelper.invokeMethodAsync('OnErrorJS', `An error occurred while loading the script: ${source}`);
            });

            scriptEl.addEventListener("load", (event) => {
                scriptEl.dataset.blazorBootstrapScriptLoaderStatus = 'loaded';
                dotNetHelper.invokeMethodAsync('OnLoadJS');
            });

            if (scriptLoaderEl != null)
                scriptLoaderEl.appendChild(scriptEl);
        }
    },
    sidebar: {
        initialize: (elementId, dotNetHelper) => {
            window.addEventListener("resize", () => {
                dotNetHelper.invokeMethodAsync('bsWindowResize', window.innerWidth);
            });
        },
        windowSize: () => window.innerWidth
    },
    splitView: {
        applyPaneSize: (state, primaryPaneSize) => {
            let normalizedPaneSize = window.blazorBootstrap.splitView.normalizePaneSize(state, primaryPaneSize);
            let availableSize = window.blazorBootstrap.splitView.getAvailableSize(state);
            let primaryPanePixels = availableSize * normalizedPaneSize / 100;

            state.primaryPaneSize = normalizedPaneSize;
            state.primaryPane.style.flexBasis = `${primaryPanePixels}px`;
        },
        clamp: (value, min, max) => Math.min(Math.max(value, min), max),
        createResizeObserver: (state) => {
            if (typeof ResizeObserver === 'undefined')
                return null;

            let resizeObserver = new ResizeObserver(() => {
                if (!state.isDragging)
                    window.blazorBootstrap.splitView.applyPaneSize(state, state.primaryPaneSize);
            });

            resizeObserver.observe(state.root);

            return resizeObserver;
        },
        dispose: (elementId) => {
            let state = window.blazorBootstrap.splitView.instances[elementId];
            if (!state)
                return;

            state.divider.removeEventListener('pointerdown', state.pointerDownHandler);
            state.divider.removeEventListener('pointermove', state.pointerMoveHandler);
            state.divider.removeEventListener('pointerup', state.pointerUpHandler);
            state.divider.removeEventListener('pointercancel', state.pointerUpHandler);
            state.divider.removeEventListener('lostpointercapture', state.lostPointerCaptureHandler);
            state.resizeObserver?.disconnect();
            state.root.classList.remove('bb-split-view-dragging');

            delete window.blazorBootstrap.splitView.instances[elementId];
        },
        emitResizeEvent: (state, methodName) => {
            if (!state.dotNetHelper)
                return;

            let primaryPaneSize = window.blazorBootstrap.splitView.roundPaneSize(state.primaryPaneSize);
            let secondaryPaneSize = window.blazorBootstrap.splitView.roundPaneSize(100 - primaryPaneSize);

            state.dotNetHelper.invokeMethodAsync(methodName, primaryPaneSize, secondaryPaneSize)
                .catch(() => {
                    // do nothing
                });
        },
        getAvailableSize: (state) => {
            let rect = state.root.getBoundingClientRect();
            let dividerRect = state.divider.getBoundingClientRect();
            let dividerSize = state.orientation === 'Horizontal' ? dividerRect.width : dividerRect.height;
            let totalSize = state.orientation === 'Horizontal' ? rect.width : rect.height;

            return Math.max(totalSize - dividerSize, 0);
        },
        getDirectChild: (root, className) => {
            let children = Array.from(root.children);
            return children.find((child) => child.classList?.contains(className)) ?? null;
        },
        initialize: (elementId, orientation, primaryPaneSize, minimumPaneSize, isDisabled, dotNetHelper) => {
            window.blazorBootstrap.splitView.dispose(elementId);

            let root = document.getElementById(elementId);
            if (!root)
                return;

            let primaryPane = window.blazorBootstrap.splitView.getDirectChild(root, 'bb-split-view-pane-primary');
            let divider = window.blazorBootstrap.splitView.getDirectChild(root, 'bb-split-view-divider');
            let secondaryPane = window.blazorBootstrap.splitView.getDirectChild(root, 'bb-split-view-pane-secondary');

            if (!primaryPane || !divider || !secondaryPane)
                return;

            let state = {
                activePointerId: null,
                divider: divider,
                dotNetHelper: dotNetHelper,
                isDisabled: isDisabled,
                isDragging: false,
                lostPointerCaptureHandler: null,
                minimumPaneSize: minimumPaneSize,
                orientation: orientation,
                pointerDownHandler: null,
                pointerMoveHandler: null,
                pointerUpHandler: null,
                primaryPane: primaryPane,
                primaryPaneSize: primaryPaneSize,
                resizeObserver: null,
                root: root,
                secondaryPane: secondaryPane,
                startPosition: 0,
                startPrimaryPaneSize: primaryPaneSize
            };

            state.pointerDownHandler = (event) => window.blazorBootstrap.splitView.onPointerDown(state, event);
            state.pointerMoveHandler = (event) => window.blazorBootstrap.splitView.onPointerMove(state, event);
            state.pointerUpHandler = (event) => window.blazorBootstrap.splitView.stopDragging(state, event);
            state.lostPointerCaptureHandler = (event) => window.blazorBootstrap.splitView.stopDragging(state, event);
            state.resizeObserver = window.blazorBootstrap.splitView.createResizeObserver(state);

            divider.addEventListener('pointerdown', state.pointerDownHandler);
            divider.addEventListener('pointermove', state.pointerMoveHandler);
            divider.addEventListener('pointerup', state.pointerUpHandler);
            divider.addEventListener('pointercancel', state.pointerUpHandler);
            divider.addEventListener('lostpointercapture', state.lostPointerCaptureHandler);

            window.blazorBootstrap.splitView.updateState(state, orientation, primaryPaneSize, minimumPaneSize, isDisabled);

            window.blazorBootstrap.splitView.instances[elementId] = state;
        },
        instances: {},
        normalizePaneSize: (state, value) => {
            let minimumPaneSize = window.blazorBootstrap.splitView.clamp(state.minimumPaneSize, 0, 50);
            return window.blazorBootstrap.splitView.clamp(value, minimumPaneSize, 100 - minimumPaneSize);
        },
        onPointerDown: (state, event) => {
            if (state.isDisabled)
                return;

            if (event.pointerType === 'mouse' && event.button !== 0)
                return;

            event.preventDefault();
            event.stopPropagation();

            state.isDragging = true;
            state.activePointerId = event.pointerId;
            state.startPosition = state.orientation === 'Horizontal' ? event.clientX : event.clientY;
            state.startPrimaryPaneSize = state.primaryPaneSize;

            state.root.classList.add('bb-split-view-dragging');
            state.divider.setPointerCapture?.(event.pointerId);

            window.blazorBootstrap.splitView.emitResizeEvent(state, 'OnResizeStartedJS');
        },
        onPointerMove: (state, event) => {
            if (!state.isDragging || state.activePointerId !== event.pointerId)
                return;

            event.preventDefault();
            event.stopPropagation();

            let currentPosition = state.orientation === 'Horizontal' ? event.clientX : event.clientY;
            let delta = currentPosition - state.startPosition;
            let availableSize = window.blazorBootstrap.splitView.getAvailableSize(state);

            if (availableSize <= 0)
                return;

            let nextPaneSize = state.startPrimaryPaneSize + (delta / availableSize * 100);
            let normalizedPaneSize = window.blazorBootstrap.splitView.normalizePaneSize(state, nextPaneSize);

            if (Math.abs(normalizedPaneSize - state.primaryPaneSize) < 0.01)
                return;

            window.blazorBootstrap.splitView.applyPaneSize(state, normalizedPaneSize);
            window.blazorBootstrap.splitView.emitResizeEvent(state, 'OnResizedJS');
        },
        roundPaneSize: (value) => Math.round(value * 100) / 100,
        stopDragging: (state, event) => {
            if (!state.isDragging)
                return;

            if (event && state.activePointerId !== event.pointerId)
                return;

            state.isDragging = false;
            state.activePointerId = null;
            state.root.classList.remove('bb-split-view-dragging');

            window.blazorBootstrap.splitView.emitResizeEvent(state, 'OnResizeEndedJS');
        },
        update: (elementId, orientation, primaryPaneSize, minimumPaneSize, isDisabled) => {
            let state = window.blazorBootstrap.splitView.instances[elementId];
            if (!state)
                return;

            window.blazorBootstrap.splitView.updateState(state, orientation, primaryPaneSize, minimumPaneSize, isDisabled);
        },
        updateState: (state, orientation, primaryPaneSize, minimumPaneSize, isDisabled) => {
            state.orientation = orientation;
            state.minimumPaneSize = minimumPaneSize;
            state.isDisabled = isDisabled;

            if (state.isDragging && isDisabled)
                window.blazorBootstrap.splitView.stopDragging(state);

            window.blazorBootstrap.splitView.applyPaneSize(state, primaryPaneSize);
        }
    },
    tabs: {
        initialize: (elementId, dotNetHelper) => {
            let navTabsEl = document.getElementById(elementId);
            if (navTabsEl == null)
                return;

            let triggerTabList = [].slice.call(navTabsEl.querySelectorAll('button.nav-link'));

            triggerTabList.forEach(function (tabEl) {
                tabEl?.addEventListener('show.bs.tab', (event) => {
                    // event.target --> active tab
                    // event.relatedTarget --> previous active tab (if available)
                    dotNetHelper.invokeMethodAsync('bsShowTab', event.target?.id, event.relatedTarget?.id);
                });
                tabEl?.addEventListener('shown.bs.tab', (event) => {
                    // event.target --> active tab
                    // event.relatedTarget --> previous active tab
                    dotNetHelper.invokeMethodAsync('bsShownTab', event.target?.id, event.relatedTarget?.id);
                });
                tabEl?.addEventListener('hide.bs.tab', (event) => {
                    // event.target --> current active tab
                    // event.relatedTarget --> new soon-to-be-active tab
                    dotNetHelper.invokeMethodAsync('bsHideTab', event.relatedTarget?.id, event.target?.id);
                });
                tabEl?.addEventListener('hidden.bs.tab', (event) => {
                    // event.target --> previous active tab
                    // event.relatedTarget --> new active tab
                    dotNetHelper.invokeMethodAsync('bsHiddenTab', event.relatedTarget?.id, event.target?.id);
                });
            });
        },
        initializeNewTab: (tabId, dotNetHelper) => {
            let tabEl = document.getElementById(tabId);
            if (tabEl == null)
                return;

            tabEl?.addEventListener('show.bs.tab', (event) => {
                // event.target --> active tab
                // event.relatedTarget --> previous active tab (if available)
                dotNetHelper.invokeMethodAsync('bsShowTab', event.target?.id, event.relatedTarget?.id);
            });
            tabEl?.addEventListener('shown.bs.tab', (event) => {
                // event.target --> active tab
                // event.relatedTarget --> previous active tab
                dotNetHelper.invokeMethodAsync('bsShownTab', event.target?.id, event.relatedTarget?.id);
            });
            tabEl?.addEventListener('hide.bs.tab', (event) => {
                // event.target --> current active tab
                // event.relatedTarget --> new soon-to-be-active tab
                dotNetHelper.invokeMethodAsync('bsHideTab', event.relatedTarget?.id, event.target?.id);
            });
            tabEl?.addEventListener('hidden.bs.tab', (event) => {
                // event.target --> previous active tab
                // event.relatedTarget --> new active tab
                dotNetHelper.invokeMethodAsync('bsHiddenTab', event.relatedTarget?.id, event.target?.id);
            });
        },
        show: (elementId) => {
            let navTabsEl = document.getElementById(elementId);
            if (navTabsEl != null)
                bootstrap?.Tab?.getOrCreateInstance(navTabsEl)?.show();
        },
        dispose: (elementId) => {
            let navTabsEl = document.getElementById(elementId);
            if (navTabsEl != null)
                bootstrap?.Tab?.getOrCreateInstance(navTabsEl)?.dispose();
        }
    },
    tagInput: {
        // Typed text stays in the browser: the script sends .NET only committed text (Enter, a separator, paste,
        // leaving the field), Backspace in an empty box, and a suggestion search after a typing pause, so a slow
        // connection never delays or reorders typing.
        initialize: (wrapperEl, inputEl, dotNetHelper) => {
            if (!wrapperEl || !inputEl)
                return;

            window.blazorBootstrap.tagInput.dispose(wrapperEl);

            const controller = new AbortController();
            const options = { signal: controller.signal };
            // pendingCommits: commits sent and not yet answered. lastValue: the box's text after the last input, to find
            // what each input inserted. searchId: the search in flight, or 0. searchRange: the value the last search was
            // for, as { start, end, value }, so the list closes when the caret leaves it. batchHasPaste: whether a paste or
            // drop was sent since the box last had no pending commit. hasTransientState: whether a refusal or report is shown
            // for the next edit to clear. mayHaveHighlight: whether Backspace was sent to .NET since the last clear.
            const state = { controller, searchTimer: 0, activeIndex: -1, hasTransientState: false, mayHaveHighlight: false, backspaceStartedWithText: false, pendingCommits: 0, lastValue: inputEl.value, searchId: 0, nextSearchId: 1, searchRange: null, batchHasPaste: false };
            wrapperEl._bbTagInput = state;

            const getSeparators = () => {
                try {
                    return JSON.parse(inputEl.dataset.bbSeparators || '[]');
                } catch {
                    return [];
                }
            };

            // Follows the text .NET returns (refused values, typed or a chosen suggestion, and values past the limit) when it
            // goes back into the box: the first separator and a space, or a tab.
            const getJoin = () => inputEl.dataset.bbJoin;

            // Returns each separator outside double quotes as { start, end }.
            const findSeparators = (text, separators) => {
                const found = [];
                let isInQuote = false;
                let i = 0;
                while (i < text.length) {
                    if (text[i] === '"') {
                        isInQuote = !isInQuote;
                        i++;
                        continue;
                    }
                    const separator = isInQuote ? null : separators.find(s => s && text.startsWith(s, i));
                    if (separator) {
                        found.push({ start: i, end: i + separator.length });
                        i += separator.length;
                        continue;
                    }
                    i++;
                }
                return found;
            };

            // Returns where the value that contains `position` starts and ends: between the separators or tabs around it,
            // without the spaces that follow a separator. A tab always splits in .NET, so it is a boundary here too.
            const getValueRange = (text, position) => {
                const separators = findSeparators(text, getSeparators().concat(['\t']));
                let start = 0;
                let end = text.length;
                for (const s of separators) {
                    if (s.end <= position)
                        start = s.end;
                    else if (s.start >= position) {
                        end = s.start;
                        break;
                    }
                }
                while (start > 0 && start < end && /\s/.test(text[start]))
                    start++;
                return { start, end };
            };

            const getCaret = () => inputEl.selectionStart ?? inputEl.value.length;

            // The value being typed: the one the caret is in.
            const getTypedValue = () => {
                const { start, end } = getValueRange(inputEl.value, getCaret());
                return inputEl.value.slice(start, end);
            };

            const invoke = async (method, ...args) => {
                try {
                    return await dotNetHelper.invokeMethodAsync(method, ...args);
                } catch {
                    // The component was disposed or the circuit disconnected; app exceptions are raised in .NET.
                    return null;
                }
            };

            const hasDataProvider = () => inputEl.dataset.bbDebounce !== undefined;
            const isListOpen = () => wrapperEl.querySelector('.bb-tag-input-suggestions') !== null;
            const getOptions = () => [...wrapperEl.querySelectorAll('.bb-tag-input-suggestion')];

            // The active suggestion is kept here, not in .NET, so arrow keys never wait for the server.
            const setActive = (index) => {
                const items = getOptions();
                state.activeIndex = index >= 0 && index < items.length ? index : -1;
                items.forEach((item, k) => {
                    const isActive = k === state.activeIndex;
                    item.classList.toggle('active', isActive);
                    item.setAttribute('aria-selected', isActive ? 'true' : 'false');
                });
                if (state.activeIndex >= 0) {
                    inputEl.setAttribute('aria-activedescendant', items[state.activeIndex].id);
                    items[state.activeIndex].scrollIntoView({ block: 'nearest' });
                } else {
                    inputEl.removeAttribute('aria-activedescendant');
                }
            };

            // Cancels a pending pause and forgets the search in flight, so its reply is ignored here.
            // Returns whether a search was in flight.
            const cancelSearch = () => {
                clearTimeout(state.searchTimer);
                state.searchTimer = 0;
                const wasInFlight = state.searchId !== 0;
                state.searchId = 0;
                return wasInFlight;
            };

            // Drops the pending pause and the search in flight, and closes the search in .NET when one was in flight or
            // `closeInDotNet` is set. Closing in .NET also cancels the search there, so the list never opens for stale text.
            const dropSearch = (closeInDotNet) => {
                if (cancelSearch() || closeInDotNet)
                    invoke('bbTagInputCloseSuggestions');
                setActive(-1);
            };

            const closeList = () => {
                state.searchRange = null;
                dropSearch(isListOpen());
            };

            const scheduleSearch = (delay) => {
                if (!hasDataProvider())
                    return;
                if (!getTypedValue().trim()) {
                    closeList();
                    return;
                }
                // The text changed while a search ran: cancel it before the next pause.
                dropSearch(false);
                state.searchTimer = setTimeout(async () => {
                    state.searchTimer = 0;
                    const id = state.nextSearchId++;
                    state.searchId = id;
                    const value = inputEl.value;
                    const range = getValueRange(value, getCaret());
                    state.searchRange = { ...range, value };
                    await invoke('bbTagInputSearch', value.slice(range.start, range.end));
                    if (state.searchId === id)
                        state.searchId = 0;
                }, delay ?? (Number(inputEl.dataset.bbDebounce) || 0));
            };

            // The list belongs to the value it was searched for: moving the caret out of that value closes it. A change
            // to the text is left to the input handler, which searches again.
            const closeListIfCaretLeft = () => {
                const range = state.searchRange;
                if (!range || document.activeElement !== inputEl || inputEl.value !== range.value || (!isListOpen() && !state.searchId))
                    return;
                const caret = getCaret();
                if (caret < range.start || (inputEl.selectionEnd ?? caret) > range.end)
                    closeList();
            };

            // Clears the Backspace highlight and the refusal or report. While a commit is in flight only the highlight goes,
            // because the commit's message may not have been shown yet.
            const clearTransientState = () => {
                if (!state.hasTransientState && !state.mayHaveHighlight)
                    return;
                const keepMessage = !state.hasTransientState;
                state.hasTransientState = false;
                state.mayHaveHighlight = false;
                invoke('bbTagInputClearTransientState', keepMessage, false);
            };

            // Sets the text box value and moves the caret to the given position when the box has focus.
            const setValue = (value, caret) => {
                inputEl.value = value;
                state.lastValue = value;
                if (document.activeElement === inputEl) {
                    const position = Math.max(0, Math.min(caret, value.length));
                    inputEl.setSelectionRange(position, position);
                }
            };

            // Returns the box's text without the range, and where the caret goes.
            const without = (start, end) => {
                const value = inputEl.value;
                const caret = getCaret();
                return [value.slice(0, start) + value.slice(end), caret >= end ? caret - (end - start) : Math.min(caret, start)];
            };

            // The text .NET returns (refused values, typed or a chosen suggestion, and values past the limit) comes back in
            // front of the box's text, followed by the join text, so the next typing always starts a new value. The caret
            // stays in the later text, or goes after the join when the box was empty. Its separators never commit it again,
            // because only a separator the user types commits. A searched value moves with the text, so its list still
            // belongs to it.
            const putBack = (keep) => {
                if (!keep)
                    return;
                const current = inputEl.value;
                const prefix = keep + getJoin();
                setValue(prefix + current, getCaret() + prefix.length);
                const range = state.searchRange;
                if (range && range.value === current)
                    state.searchRange = { start: range.start + prefix.length, end: range.end + prefix.length, value: inputEl.value };
            };

            // Leaves `remainder` in the box at once and sends the call to .NET. The field is marked as holding a refusal
            // or report only when the last pending reply arrives, so typing while a commit is in flight never clears a
            // message before it is shown.
            const send = async (method, args, remainder, caret, isPaste) => {
                // A search still running would open the list for text that has left the box.
                state.searchRange = null;
                dropSearch(false);
                setValue(remainder, caret);
                state.hasTransientState = false;
                state.pendingCommits++;
                if (isPaste)
                    state.batchHasPaste = true;
                const keep = await invoke(method, ...args);
                state.pendingCommits--;
                putBack(keep);
                if (state.pendingCommits !== 0)
                    return;
                const hadPaste = state.batchHasPaste;
                state.batchHasPaste = false;
                if (keep || inputEl.value !== '') {
                    state.hasTransientState = true;
                    return;
                }
                // An empty box takes an earlier refusal with it, because the text it described is gone. After a paste, .NET
                // keeps the paste's report, whose refused values are not in the box, and a Backspace highlight set since; the next
                // edit clears both.
                state.hasTransientState = hadPaste;
                invoke('bbTagInputClearTransientState', false, hadPaste);
            };

            // Commits the box's text from `start` to `end`.
            const commit = (start, end) => {
                const text = inputEl.value.slice(start, end);
                if (!text.trim())
                    return;
                const [remainder, caret] = without(start, end);
                send('bbTagInputCommit', [text, false], remainder, caret, false);
            };

            // Commits pasted or dropped text only; the box keeps its text, without the selection the text replaced.
            const commitPasted = (text, start, end) => {
                if (end > start)
                    clearTransientState();
                const [remainder, caret] = without(start, end);
                send('bbTagInputCommit', [text, true], remainder, caret, true);
            };

            // Returns `end` moved past a separator that directly follows it (spaces aside) and the spaces after that
            // separator, so taking a value out of the box never leaves an empty value in front of the next one.
            const skipNextSeparator = (value, end) => {
                const next = findSeparators(value.slice(end), getSeparators())[0];
                if (!next || value.slice(end, end + next.start).trim())
                    return end;
                end += next.end;
                while (end < value.length && /\s/.test(value[end]))
                    end++;
                return end;
            };

            // Whether pasted or dropped text holds a separator, line break or tab outside quotes.
            const holdsSeparator = (text) => findSeparators(text, getSeparators().concat(['\r', '\n', '\t'])).length > 0;

            const commitAll = () => commit(0, inputEl.value.length);

            // Replaces only the value the list was searched for, which the caret is still in; the text before and after
            // it stays. When the caret has left that value, or the text changed since the search, the list closes instead.
            const selectSuggestion = (value) => {
                const searched = state.searchRange;
                const { start, end } = getValueRange(inputEl.value, getCaret());
                if (!searched || start !== searched.start || inputEl.value !== searched.value) {
                    closeList();
                    return;
                }
                const [remainder, caret] = without(start, skipNextSeparator(inputEl.value, end));
                send('bbTagInputSelectSuggestion', [value], remainder, caret, false);
            };

            const onTextChanged = () => {
                clearTransientState();
                const value = inputEl.value;
                const previous = state.lastValue;
                state.lastValue = value;
                // What this input inserted ends at the caret, when the text around it is unchanged; otherwise it lies
                // between the starts and the ends the old and new text share. The caret tells `blazor,|, wasm` from
                // `blazor,, |wasm`, which the shared text alone cannot.
                let from;
                let to;
                const caretEnd = inputEl.selectionEnd;
                const inserted = value.length - previous.length;
                const caretStart = caretEnd === null || caretEnd === undefined ? -1 : caretEnd - inserted;
                if (inserted > 0 && caretStart >= 0 && value.slice(0, caretStart) + value.slice(caretEnd) === previous) {
                    from = caretStart;
                    to = caretEnd;
                } else {
                    const shortest = Math.min(previous.length, value.length);
                    from = 0;
                    while (from < shortest && previous[from] === value[from])
                        from++;
                    let tail = 0;
                    while (tail < shortest - from && previous[previous.length - 1 - tail] === value[value.length - 1 - tail])
                        tail++;
                    to = value.length - tail;
                }
                // Only a separator this input typed commits, so separators already in the box, such as those of text
                // put back, never do, and an edit inside that text commits nothing.
                const typed = from < to ? findSeparators(value, getSeparators()).filter(s => s.end > from && s.end <= to) : [];
                if (typed.length === 0) {
                    scheduleSearch();
                    return;
                }
                // Commits the value the first typed separator closes, through the last typed separator. A separator that
                // directly follows (spaces aside) would leave an empty value at the front of the box, so it goes too.
                const { start } = getValueRange(value, typed[0].start);
                commit(start, skipNextSeparator(value, typed[typed.length - 1].end));
            };

            inputEl.addEventListener('keydown', (e) => {
                // Enter that confirms an IME composition is not a commit (keyCode 229 covers Safari). Other keys that
                // report keyCode 229, such as Backspace on some Android keyboards, are handled.
                if (e.isComposing || (e.keyCode === 229 && e.key === 'Enter'))
                    return;

                if (e.key === 'ArrowDown' || e.key === 'ArrowUp') {
                    const items = getOptions();
                    if (items.length === 0) {
                        if (e.key === 'ArrowDown' && hasDataProvider() && getTypedValue().trim()) {
                            e.preventDefault();
                            scheduleSearch(0);
                        }
                        return;
                    }
                    e.preventDefault();
                    const step = e.key === 'ArrowDown' ? 1 : -1;
                    const next = state.activeIndex < 0 ? (step > 0 ? 0 : items.length - 1) : (state.activeIndex + step + items.length) % items.length;
                    setActive(next);
                }
                else if (e.key === 'Enter') {
                    const active = getOptions()[state.activeIndex];
                    if (active) {
                        e.preventDefault();
                        selectSuggestion(active.dataset.bbValue);
                        return;
                    }
                    if (!inputEl.value.trim())
                        return; // an empty box lets Enter submit the form
                    e.preventDefault();
                    commitAll();
                }
                else if (e.key === 'Backspace') {
                    if (!e.repeat)
                        state.backspaceStartedWithText = inputEl.value !== '';
                    // Only a fresh press in a box that was already empty touches a tag; holding Backspace never does.
                    if (e.repeat || state.backspaceStartedWithText || inputEl.value !== '')
                        return;
                    // Set before the reply, so an edit or leaving the field on a slow connection still clears the highlight.
                    state.mayHaveHighlight = true;
                    invoke('bbTagInputSelectOrRemoveLastTag');
                }
                else if (e.key === 'Escape') {
                    if (isListOpen() || state.searchTimer || state.searchId) {
                        // Escape closes the list only, not a surrounding modal or offcanvas.
                        e.preventDefault();
                        e.stopPropagation();
                        closeList();
                    }
                    // Escape clears the Backspace highlight only; a refusal stays until the text changes.
                    invoke('bbTagInputClearTransientState', true, false);
                }
            }, options);

            // Separators are found in the text after each input, so on-screen keyboards that report keyCode 229 work too.
            inputEl.addEventListener('input', (e) => {
                if (!e.isComposing)
                    onTextChanged();
            }, options);

            inputEl.addEventListener('compositionend', onTextChanged, options);

            inputEl.addEventListener('paste', (e) => {
                const pasted = e.clipboardData?.getData('text') ?? '';
                // Pasted text with no separator, line break or tab outside quotes is ordinary text, whatever the box holds.
                if (!holdsSeparator(pasted))
                    return;
                e.preventDefault();
                const start = getCaret();
                commitPasted(pasted, start, inputEl.selectionEnd ?? start);
            }, options);

            // Dropped text follows the paste rule, so a dropped list is never merged into one value. The box keeps its text.
            inputEl.addEventListener('drop', (e) => {
                const dropped = e.dataTransfer?.getData('text/plain') ?? '';
                if (!holdsSeparator(dropped))
                    return;
                e.preventDefault();
                const caret = getCaret();
                commitPasted(dropped, caret, caret);
            }, options);

            document.addEventListener('selectionchange', closeListIfCaretLeft, options);
            inputEl.addEventListener('keyup', closeListIfCaretLeft, options);
            inputEl.addEventListener('click', closeListIfCaretLeft, options);

            // Leaving the field (not moving between its own buttons) adds pending text. Switching windows does not.
            wrapperEl.addEventListener('focusout', (e) => {
                if (e.relatedTarget && wrapperEl.contains(e.relatedTarget))
                    return;
                if (!document.hasFocus())
                    return;
                clearTransientState();
                if (inputEl.value.trim())
                    commitAll();
                else
                    closeList();
            }, options);

            // A click on the field's empty area, a tag or a suggestion keeps focus in the text box.
            wrapperEl.addEventListener('mousedown', (e) => {
                if (inputEl.disabled || e.target === inputEl || e.target.closest('button'))
                    return;
                e.preventDefault();
                inputEl.focus();
            }, options);

            wrapperEl.addEventListener('click', (e) => {
                const item = e.target.closest('.bb-tag-input-suggestion');
                if (item && wrapperEl.contains(item))
                    selectSuggestion(item.dataset.bbValue);
            }, options);
        },
        dispose: (wrapperEl) => {
            const state = wrapperEl?._bbTagInput;
            if (!state)
                return;
            clearTimeout(state.searchTimer);
            state.controller.abort();
            delete wrapperEl._bbTagInput;
        },
        focusInput: (inputEl) => {
            inputEl?.focus();
        }
    },
    timeInput: {
        setValue: (elementId, value) => {
            document.getElementById(elementId).value = value;
        }
    },
    toasts: {
        // `key` (optional) is unique to the component, so a toast that shares its id with another (an id set by the app)
        // still reaches its own element in hide and dispose; without it, the id is the key.
        show: (elementId, autohide, delay, dotNetHelper, key) => {
            let toastEl = document.getElementById(elementId);
            if (toastEl == null)
                return;

            let options = { animation: true, autohide: autohide, delay: delay };
            // Kept so dispose finds it after Blazor has removed it from the page (removed in dispose).
            window.blazorBootstrap.toasts.elements.set(key ?? elementId, toastEl);
            // ShowAsync can run again for the same toast; add its listeners once.
            if (toastEl.bbHasToastListeners) {
                bootstrap?.Toast?.getOrCreateInstance(toastEl, options)?.show();
                return;
            }
            toastEl.bbHasToastListeners = true;

            toastEl.addEventListener('show.bs.toast', function (event) {
                // A show during the hide transition would be undone by the hide's queued completion, and Blazor may
                // remove the toast once it has hidden; let the hide finish.
                if (window.blazorBootstrap.toasts.isHiding(toastEl)) {
                    event.preventDefault();
                    return;
                }
                toastEl.bbIsHiding = false;
                dotNetHelper.invokeMethodAsync('bsShowToast');
            });
            toastEl.addEventListener('shown.bs.toast', function () {
                window.blazorBootstrap.toasts.disposeIfPending(toastEl);
                if (!toastEl.isConnected) // removed by Blazor (disposed) while it was showing
                    return;
                dotNetHelper.invokeMethodAsync('bsShownToast');
            });
            toastEl.addEventListener('hide.bs.toast', function (event) {
                // Bootstrap's Toast checks only its 'show' class, which stays until the hide transition ends, so a second
                // hide (autohide, the Toasts stack limit or code) queues a second completion. Once the first completes,
                // Blazor removes and disposes the toast, and the second then throws on the disposed instance. Let one hide
                // run at a time.
                if (window.blazorBootstrap.toasts.isHiding(toastEl)) {
                    event.preventDefault();
                    return;
                }
                toastEl.bbIsHiding = true;
                toastEl.bbHidingInstance = bootstrap?.Toast?.getInstance(toastEl) ?? null;
                // A listener after this one may cancel the hide; then no 'hidden' follows.
                queueMicrotask(() => {
                    if (event.defaultPrevented)
                        toastEl.bbIsHiding = false;
                });
                if (!toastEl.isConnected) // removed by Blazor (disposed), for example when the user navigated away
                    return;
                dotNetHelper.invokeMethodAsync('bsHideToast');
            });
            toastEl.addEventListener('hidden.bs.toast', function () {
                toastEl.bbIsHiding = false;
                toastEl.bbHidingInstance = null;
                window.blazorBootstrap.toasts.disposeIfPending(toastEl);
                if (!toastEl.isConnected) // removed by Blazor (disposed), for example when the user navigated away
                    return;
                dotNetHelper.invokeMethodAsync('bsHiddenToast');
            });

            bootstrap?.Toast?.getOrCreateInstance(toastEl, options)?.show();
        },
        hide: (elementId, key) => {
            let toastEl = (key != null ? window.blazorBootstrap.toasts.elements.get(key) : null) ?? document.getElementById(elementId);
            if (toastEl != null)
                bootstrap?.Toast?.getOrCreateInstance(toastEl)?.hide();
        },
        // Whether the toast's hide transition is still running. Only the instance that began the hide counts: if other
        // code disposed it meanwhile, its 'hidden' never comes, and a new instance must be able to show and hide.
        isHiding: (toastEl) => toastEl.bbIsHiding === true && toastEl.bbHidingInstance != null
            && bootstrap?.Toast?.getInstance(toastEl) === toastEl.bbHidingInstance,
        elements: new Map(),
        dispose: (elementId, key) => {
            let elements = window.blazorBootstrap.toasts.elements;
            // With a key, only the element shown under it (none if it was never shown); the id may name another toast.
            let toastEl = key != null ? elements.get(key) : (document.getElementById(elementId) ?? elements.get(elementId));
            elements.delete(key ?? elementId);
            if (toastEl == null)
                return;
            let instance = bootstrap?.Toast?.getInstance(toastEl);
            if (instance == null)
                return;
            // Disposing during the show or hide transition leaves its queued completion to run on a disposed instance and
            // throw; dispose once it has shown or hidden instead.
            if (window.blazorBootstrap.toasts.isTransitioning(toastEl, instance)) {
                toastEl.bbDisposePending = true;
                return;
            }
            instance.dispose();
        },
        // Bootstrap marks both its show and hide transitions with 'showing', and both run while the toast has 'show'.
        // A 'showing' left behind by an instance that other code disposed mid-transition has no 'show' (Bootstrap's
        // dispose removes it), and no 'shown' or 'hidden' will follow, so it does not count.
        isTransitioning: (toastEl, instance) => toastEl.classList.contains('showing') && instance?.isShown?.() === true,
        // Called from the 'shown' and 'hidden' listeners. Bootstrap's show completion still schedules the autohide after
        // 'shown', so dispose on the next task. If a new show or hide has started meanwhile, wait for that one too.
        disposeIfPending: (toastEl) => {
            if (!toastEl.bbDisposePending)
                return;
            toastEl.bbDisposePending = false;
            setTimeout(() => {
                let instance = bootstrap?.Toast?.getInstance(toastEl);
                if (instance == null)
                    return;
                if (window.blazorBootstrap.toasts.isTransitioning(toastEl, instance)) {
                    toastEl.bbDisposePending = true;
                    return;
                }
                instance.dispose();
            }, 0);
        }
    },
    tooltip: {
        // Bootstrap copies the title into 'aria-label' once, when it creates a tooltip on an element that has neither
        // a non-empty 'aria-label' nor text. Record that derived name so it can follow later title changes; a name
        // the author set is never recorded, so it is left alone.
        getOrCreate: (elementRef) => {
            const hadName = !!elementRef.getAttribute('aria-label');
            const tooltip = bootstrap?.Tooltip?.getOrCreateInstance(elementRef);
            const name = elementRef.getAttribute('aria-label');
            if (!hadName && name)
                elementRef.setAttribute('data-bb-tooltip-name', name);
            return tooltip;
        },
        initialize: (elementRef) => {
            if (elementRef != null)
                window.blazorBootstrap.tooltip.getOrCreate(elementRef);
        },
        show: (elementRef) => {
            if (elementRef != null)
                window.blazorBootstrap.tooltip.getOrCreate(elementRef)?.show();
        },
        // Keeps the stored title and a name derived from it in step with the title; a blank title removes both.
        // A name is tracked by its value, so an author 'aria-label' added later with exactly the derived text is
        // treated as derived; any other value is left alone.
        syncName: (elementRef, title) => {
            if (elementRef == null)
                return;

            const hasTitle = typeof title === 'string' && !!title.trim();

            // Bootstrap's dispose writes 'data-bs-original-title' back into 'title', so it must not keep an old title.
            if (hasTitle)
                elementRef.setAttribute('data-bs-original-title', title);
            else
                elementRef.removeAttribute('data-bs-original-title');

            const derivedName = elementRef.getAttribute('data-bb-tooltip-name');
            if (derivedName === null) {
                // Derive the name the way Bootstrap would (no name and no text), also while no tooltip exists,
                // for example on a disabled button.
                if (hasTitle && !elementRef.getAttribute('aria-label') && !elementRef.textContent.trim()) {
                    elementRef.setAttribute('aria-label', title);
                    elementRef.setAttribute('data-bb-tooltip-name', title);
                }
                return;
            }

            // The author (or another script) replaced the derived name: it is no longer ours to change.
            if (elementRef.getAttribute('aria-label') !== derivedName) {
                elementRef.removeAttribute('data-bb-tooltip-name');
                return;
            }

            if (hasTitle) {
                elementRef.setAttribute('aria-label', title);
                elementRef.setAttribute('data-bb-tooltip-name', title);
            } else {
                elementRef.removeAttribute('aria-label');
                elementRef.removeAttribute('data-bb-tooltip-name');
            }
        },
        update: (elementRef, title) => {
            if (elementRef != null) {
                window.blazorBootstrap.tooltip.getOrCreate(elementRef)?.update();

                // Sets the stored title (Bootstrap reads it when the tooltip shows) and keeps a derived name in step.
                if (title !== undefined)
                    window.blazorBootstrap.tooltip.syncName(elementRef, title);
            }
        },
        dispose: (elementRef) => {
            // Dispose only an existing tooltip: creating one here would derive a name and restore an old title.
            if (elementRef != null)
                bootstrap?.Tooltip?.getInstance(elementRef)?.dispose();
        }
    },
    treeview: {
        initialize: (elementId, dotNetHelper) => {
            window.addEventListener("resize", () => {
                dotNetHelper.invokeMethodAsync('bsWindowResize', window.innerWidth);
            });
        },
        windowSize: () => window.innerWidth
    },
    // global function
    focusInputElement(elementId) {
        const element = document.getElementById(elementId);
        if (element) {
            element.focus();
        }
    },
    hasInvalidChars: (input, validChars) => {
        if (input.length <= 0 || validChars.length <= 0)
            return false;

        let inputCharArr = input.split('');
        for (let i = 0; i < inputCharArr.length; i++) {
            if (!validChars.includes(inputCharArr[i]))
                return true;
        }

        return false;
    },
    invokeMethodAsync: (callbackEventName, dotNetHelper) => {
        dotNetHelper.invokeMethodAsync(callbackEventName);
    },
    scrollToElementBottom: (elementId) => {
        let el = document.getElementById(elementId);
        if (el)
            el.scrollTop = el.scrollHeight;
    },
    scrollToElementTop: (elementId) => {
        let el = document.getElementById(elementId);
        if (el)
            el.scrollTop = 0;
    },
    setInputElementValue: (elementId, value) => {
        const element = document.getElementById(elementId);
        if (element) {
            element.value = value;
        }
    }
}

// Firefox starts an HTML drag only when the drag carries data, and the grid's column chooser starts its drag from .NET,
// which cannot set any; give chooser drags an empty text payload.
document.addEventListener('dragstart', (event) => {
    if (event.dataTransfer && event.target instanceof Element && event.target.closest('.bb-grid-column-chooser-list'))
        event.dataTransfer.setData('text/plain', '');
});

// Track open Modals and Offcanvases from the start (see modal.releasePage).
window.blazorBootstrap.modal.trackOverlays();
