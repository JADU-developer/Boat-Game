using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class PlayerStanceVignette : MonoBehaviour
{
    [SerializeField] private float minVignette = 0.1f;
    [SerializeField] private float maxVignette = 0.35f;
    [SerializeField] private float vignetteResponse = 10f;
    private PostProcessProfile _profile;
    private Vignette _vignette;
    public void Initialize(PostProcessProfile profile)
    {
        _profile = profile;

        if(!profile.TryGetSettings(out _vignette))
            _vignette = profile.AddSettings<Vignette>();

        _vignette.intensity.Override(minVignette);
    }

    public void UpdateVignette(float deltaTime , Stance stance)
    {
        float targetIntensity = stance is Stance.Stand ? minVignette : maxVignette;

        _vignette.intensity.value = Mathf.Lerp(_vignette.intensity.value , targetIntensity , 1f - Mathf.Exp(-vignetteResponse * deltaTime));
    }
}
