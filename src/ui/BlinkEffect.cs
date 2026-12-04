using Godot;

[Tool]
[GlobalClass]
public partial class BlinkEffect : RichTextEffect
{
    public string bbcode = "blink";

    public override bool _ProcessCustomFX(CharFXTransform charFx)
    {
        // Ottiene la frequenza passata nel BBCode (es. [blink freq=2.0]) o usa 2.0 come default
        float freq = charFx.Env.TryGetValue("freq", out Variant freqValue) ? freqValue.AsSingle() : 2.0f;

        // Calcola il tempo corrente del carattere
        double time = charFx.ElapsedTime * freq;

        // Usa il modulo per creare un'onda quadra netta (acceso/spento)
        Color color = charFx.Color;
        color.A = time % 2.0 < 1.0 ? 0.0f : 1.0f;
        charFx.Color = color;

        return true;
    }
}
