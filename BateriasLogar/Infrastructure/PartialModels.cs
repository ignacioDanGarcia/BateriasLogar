namespace BateriasLogar;

public record PageHeroModel(
    string Eyebrow,
    string Title,
    string Lead,
    string ImageSrc,
    string ImageAlt,
    int ImageWidth,
    int ImageHeight,
    string CtaText,
    string CtaUrl);

public record CtaBandModel(string Title, string Text, string CtaText, string CtaUrl);
