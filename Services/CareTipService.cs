using Greenspace.Models;

namespace Greenspace.Services;

public class CareTipService
{
    private static readonly List<CareTip> _tips = new()
    {
        new() { Id = 1, SpeciesKey = "cactus", TipType = "Watering",
            Text = "Кактус поливают редко — раз в 2–3 недели летом и раз в месяц зимой. Вода отстоянная, комнатной температуры. Перелив опаснее засухи." },
        new() { Id = 2, SpeciesKey = "cactus", TipType = "Location",
            Text = "Кактусу нужно много солнца — лучшее место на южном подоконнике. Избегайте ванной и тёмных углов." },
        new() { Id = 3, SpeciesKey = "cactus", TipType = "General",
            Text = "Летом кактус можно выносить на балкон, постепенно приучая к прямым лучам." },

        new() { Id = 4, SpeciesKey = "ficus", TipType = "Watering",
            Text = "Фикус поливают 1–2 раза в неделю, когда верхний слой почвы подсох. Вода мягкая, комнатной температуры." },
        new() { Id = 5, SpeciesKey = "ficus", TipType = "Location",
            Text = "Фикусу подойдёт светлое место без сквозняков — подоконник с рассеянным светом или угол у окна." },
        new() { Id = 6, SpeciesKey = "ficus", TipType = "General",
            Text = "Раз в месяц протирайте листья влажной тканью." },

        new() { Id = 7, SpeciesKey = "orchid", TipType = "Watering",
            Text = "Орхидею поливают погружением раз в 7–10 дней. Вода тёплая, отстоянная. Не оставляйте воду в поддоне." },
        new() { Id = 8, SpeciesKey = "orchid", TipType = "Location",
            Text = "Орхидее нужно рассеянное освещение — восточное или западное окно." },
        new() { Id = 9, SpeciesKey = "orchid", TipType = "General",
            Text = "Орхидея не любит пересадку во время цветения — дождитесь, пока опадут цветы." }
    };

    public CareTip? Get(string? speciesKey, string tipType) =>
        _tips.FirstOrDefault(t => t.SpeciesKey == speciesKey && t.TipType == tipType);
}