using UnityEngine;
using Reusable.Letterbox;
public class LetterboxExample : MonoBehaviour
{
    [SerializeField] CinematicLetterbox letterbox;
    [ContextMenu("Show bars")]
    void Show() => letterbox.Show();
    [ContextMenu("Hide bars")]
    void Hide() => letterbox.Hide();
}
