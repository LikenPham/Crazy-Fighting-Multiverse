using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatBar : MonoBehaviour
{
    [SerializeField] private Image fill;               // thanh chính, tụt/tăng ngay
    [SerializeField] private Image trail;              // thanh phía sau, tụt chậm (có thể bỏ trống)
    [SerializeField] private TMP_Text valueText;       // "80 / 100" (có thể bỏ trống)

    [Header("Trail")]
    [SerializeField] private float trailDelay = 0.4f;  // chờ bao lâu rồi mới tụt
    [SerializeField] private float trailSpeed = 0.8f;  // tốc độ tụt (đơn vị: 1 = cả thanh/giây)

    private float target;
    private float trailTimer;

    public void SetValue2(float current, float max) => SetValue(current, max);

    public void SetValue(float current, float max, bool instant = false)
    {
        target = max > 0f ? Mathf.Clamp01(current / max) : 0f;
        fill.fillAmount = target;

        if (valueText != null)
            valueText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";

        if (trail == null) return;

        if (instant || target > trail.fillAmount)
            trail.fillAmount = target;      // hồi máu/năng lượng thì trail bám theo luôn
        else
            trailTimer = trailDelay;        // mất máu thì chờ rồi mới tụt
    }

    private void Update()
    {
        if (trail == null || trail.fillAmount <= target) return;

        if (trailTimer > 0f)
        {
            trailTimer -= Time.deltaTime;
            return;
        }

        trail.fillAmount = Mathf.MoveTowards(trail.fillAmount, target, trailSpeed * Time.deltaTime);
    }
}