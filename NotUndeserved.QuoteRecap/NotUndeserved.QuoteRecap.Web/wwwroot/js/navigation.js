
let sectionObserver = null;

export function observeSections(dotNetHelper) {
    if (sectionObserver !== null) {
        sectionObserver.disconnect();
    }

    const sections = document.querySelectorAll(
        ".hero-section[id], .content-section[id], .overview-stats"
    );

    const observedSections = new Map();
    let activeSectionId = null;

    sectionObserver = new IntersectionObserver(async (entries) => {
        for (const entry of entries) {
            const sectionId = entry.target.classList.contains("overview-stats")
                ? "overview"
                : entry.target.id;

            observedSections.set(sectionId, entry);
        }

        const visibleSections = Array.from(observedSections.entries())
            .filter(([sectionId, entry]) =>
                entry.isIntersecting &&
                entry.intersectionRect.height > 0
            );

        if (visibleSections.length === 0) {
            return;
        }

        visibleSections.sort((first, second) => {
            return second[1].intersectionRect.height -
                first[1].intersectionRect.height;
        });

        const currentSectionId = visibleSections[0][0];

        if (currentSectionId !== activeSectionId) {
            activeSectionId = currentSectionId;

            await dotNetHelper.invokeMethodAsync(
                "SetActiveSection",
                activeSectionId
            );
        }
    }, {
        rootMargin: "-15% 0px -70% 0px",
        threshold: [0, 0.1, 0.25, 0.5, 0.75, 1]
    });

    sections.forEach(section => {
        sectionObserver.observe(section);
    });
}

export function disconnectSections() {
    if (sectionObserver !== null) {
        sectionObserver.disconnect();
        sectionObserver = null;
    }
}