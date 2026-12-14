// FlashlightController.cs
// Nereye atanir: Kameranin altindaki Flashlight objesi (SpotLight'li Light bileseni).
// F tusu ile ac/kapa; pil bittikce titrer, sifirda kapanir. Kapaliyken yavas sarj olur.

using System;
using UnityEngine;
using UnityEngine.Events;

public class FlashlightController : MonoBehaviour
{
    [Header("Isik")]
    public Light spotlight; // Bos birakilirsa bu objedeki Light alinir

    [Header("Tus")]
    public KeyCode toggleKey = KeyCode.F;

    [Header("Pil")]
    public float maxBattery = 100f;
    public float drainPerSecond = 0.8f;   // ~125 saniye surekli acik kalir
    public float rechargePerSecond = 2f;
    public bool rechargeWhenOff = true;

    [Header("Titreme")]
    public float lowBatteryThreshold = 25f;
    public float criticalBatteryThreshold = 10f;
    public float flickerInterval = 0.06f;

    [Header("Olaylar")]
    public UnityEvent OnTurnedOn;
    public UnityEvent OnTurnedOff;

    private float battery;
    private float baseIntensity;
    private float flickerTimer;
    private bool isOn;

    public bool IsOn { get { return isOn; } }
    public float Battery01 { get { return maxBattery > 0f ? battery / maxBattery : 0f; } }

    // UI pil bari icin: her kare 0..1 arasi pil seviyesini yollar (opsiyonel baglanti)
    public event Action<float> BatteryChanged;

    void Awake()
    {
        if (spotlight == null)
            spotlight = GetComponent<Light>();
        battery = maxBattery;
    }

    void Start()
    {
        if (spotlight != null)
        {
            spotlight.type = LightType.Spot;
            baseIntensity = spotlight.intensity;
        }
        SetOn(false); // Oyun el fenersiz baslar, oyuncu F'e basar
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
            Toggle();

        if (isOn)
        {
            battery -= drainPerSecond * Time.deltaTime;
            if (battery <= 0f)
            {
                battery = 0f;
                SetOn(false);
            }
        }
        else if (rechargeWhenOff && battery < maxBattery)
        {
            battery = Mathf.Min(maxBattery, battery + rechargePerSecond * Time.deltaTime);
        }

        UpdateIntensity();

        if (BatteryChanged != null)
            BatteryChanged(Battery01);
    }

    public void Toggle()
    {
        SetOn(!isOn);
    }

    public void SetOn(bool value)
    {
        isOn = value;

        if (spotlight != null)
        {
            spotlight.enabled = isOn;
            if (isOn)
                spotlight.intensity = baseIntensity;
        }

        if (isOn)
        {
            if (OnTurnedOn != null) OnTurnedOn.Invoke();
        }
        else
        {
            if (OnTurnedOff != null) OnTurnedOff.Invoke();
        }
    }

    // Pil esyasi toplayan baska bir script bunu cagirabilir
    public void AddBattery(float amount)
    {
        battery = Mathf.Clamp(battery + amount, 0f, maxBattery);
    }

    void UpdateIntensity()
    {
        if (spotlight == null || !isOn)
            return;

        if (battery <= criticalBatteryThreshold)
        {
            // Kritik pil: sert titreme, ara sira tamamen soner
            flickerTimer -= Time.deltaTime;
            if (flickerTimer <= 0f)
            {
                flickerTimer = flickerInterval;
                spotlight.intensity = baseIntensity * UnityEngine.Random.Range(0.05f, 1f);
                if (UnityEngine.Random.value < 0.25f)
                    spotlight.intensity = 0f;
            }
        }
        else if (battery <= lowBatteryThreshold)
        {
            // Pil azaliyor: hafif titreme
            float health = battery / lowBatteryThreshold; // 0..1
            flickerTimer -= Time.deltaTime;
            if (flickerTimer <= 0f)
            {
                flickerTimer = flickerInterval;
                spotlight.intensity = baseIntensity * UnityEngine.Random.Range(0.45f, 0.65f + 0.35f * health);
            }
        }
        else
        {
            spotlight.intensity = baseIntensity;
        }
    }
}
