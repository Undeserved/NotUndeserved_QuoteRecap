
const CANVAS_WIDTH = 768;
const CANVAS_HEIGHT = 384;
const MIN_FONT_SIZE = 14;
const MAX_FONT_SIZE = 48;
const WORD_PADDING = 5;
const PLACEMENT_ATTEMPTS = 3500;
const FONT_FAMILY = "'Press Start 2P', Arial, sans-serif";

export async function renderWordCloud(canvas, items) {
    console.log("WordCloud renderer invoked.", canvas, items);

    if (!canvas || !Array.isArray(items)) {
        console.error("Invalid canvas or word cloud data.");
        return;
    }

    const loadedFonts = await document.fonts.load(`16px ${FONT_FAMILY}`);

    const context = canvas.getContext("2d");

    if (!context) {
        console.error("Unable to get canvas context.");
        return;
    }

    console.log("Loaded fonts:", loadedFonts);
    console.log("Press Start 2P available:", document.fonts.check(`16px ${FONT_FAMILY}`));
    console.log("Canvas context:", context);
    console.log("Received entries:", items.length);
    console.log("First entry:", items[0]);

    context.clearRect(0, 0, CANVAS_WIDTH, CANVAS_HEIGHT);
    context.textBaseline = "alphabetic";

    const validItems = items
        .map(item => ({
            word: item.word ?? item.Word,
            count: Number(item.count ?? item.Count),
            colour: item.colour ?? item.Colour
        }))
        .filter(item =>
            typeof item.word === "string" &&
            item.word.trim().length > 0 &&
            Number.isFinite(item.count) &&
            item.count > 0
        )
        .sort((first, second) => second.count - first.count);

    console.log("Valid items:", validItems.length);

    if (validItems.length === 0) {
        console.warn("No valid word cloud entries found.");
        return;
    }

    console.log("Starting placement loop.");

    const counts = validItems.map(item => item.count);
    const minimumCount = Math.min(...counts);
    const maximumCount = Math.max(...counts);
    const placedWords = [];

    let placedCount = 0;
    let rejectedCount = 0;

    for (const item of validItems) {
        console.log("Processing:", item.word, item.count);

        const word = item.word.trim();
        const fontSize = getFontSize(item.count, minimumCount, maximumCount);

        context.font = `${fontSize}px ${FONT_FAMILY}`;

        const metrics = context.measureText(word);
        const textWidth = Math.ceil(metrics.width);
        const ascent = Math.ceil(metrics.actualBoundingBoxAscent || fontSize * 0.8);
        const descent = Math.ceil(metrics.actualBoundingBoxDescent || fontSize * 0.25);
        const textHeight = ascent + descent;

        const boxWidth = textWidth + WORD_PADDING * 2;
        const boxHeight = textHeight + WORD_PADDING * 2;

        if (boxWidth > CANVAS_WIDTH || boxHeight > CANVAS_HEIGHT) {
            rejectedCount++;
            console.warn("Word exceeds canvas dimensions:", word);
            continue;
        }

        const position = findPosition(boxWidth, boxHeight, placedWords);

        if (position === null) {
            rejectedCount++;
            console.warn("Unable to place word:", word, {
                fontSize,
                boxWidth,
                boxHeight
            });
            continue;
        }

        placedCount++;

        const bounds = {
            x: position.x,
            y: position.y,
            width: boxWidth,
            height: boxHeight
        };

        placedWords.push(bounds);

        context.font = `${fontSize}px ${FONT_FAMILY}`;
        context.fillStyle = item.colour ?? getRandomColour();
        context.fillText(
            word,
            position.x + WORD_PADDING,
            position.y + WORD_PADDING + ascent
        );
    }

    console.log("Word placement results:", {
        placed: placedCount,
        rejected: rejectedCount
    });

    console.log("Finished rendering word cloud.");
}

function getFontSize(count, minimumCount, maximumCount) {
    if (maximumCount === minimumCount) {
        return Math.round((MIN_FONT_SIZE + MAX_FONT_SIZE) / 2);
    }

    const normalisedCount = (count - minimumCount) / (maximumCount - minimumCount);
    const scaledCount = Math.sqrt(normalisedCount);

    return Math.round(MIN_FONT_SIZE + scaledCount * (MAX_FONT_SIZE - MIN_FONT_SIZE));
}

function findPosition(width, height, placedWords) {
    for (let attempt = 0; attempt < PLACEMENT_ATTEMPTS; attempt++) {
        const x = Math.floor(Math.random() * (CANVAS_WIDTH - width + 1));
        const y = Math.floor(Math.random() * (CANVAS_HEIGHT - height + 1));

        const candidate = { x, y, width, height };

        if (!placedWords.some(existing => rectanglesOverlap(candidate, existing))) {
            return { x, y };
        }
    }

    return null;
}

function rectanglesOverlap(first, second) {
    return first.x < second.x + second.width &&
        first.x + first.width > second.x &&
        first.y < second.y + second.height &&
        first.y + first.height > second.y;
}

function getRandomColour() {
    const red = Math.floor(Math.random() * 255);
    const green = Math.floor(Math.random() * 255);
    const blue = Math.floor(Math.random() * 255);

    return `rgb(${red}, ${green}, ${blue})`;
}