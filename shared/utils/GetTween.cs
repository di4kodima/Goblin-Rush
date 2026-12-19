using Godot;

public static class TweenHelper
{
  public static Tween GetTween(
    Node owner,
    ref Tween currentTween,
    Tween.EaseType ease = Tween.EaseType.OutIn,
    Tween.TransitionType trans = Tween.TransitionType.Linear)
  {
    if (owner == null || !GodotObject.IsInstanceValid(owner))
      return null;

    if (currentTween != null && currentTween.IsValid())
      currentTween.Kill();

    currentTween = owner.CreateTween();
    currentTween.SetEase(ease);
    currentTween.SetTrans(trans);
    return currentTween;
  }
}
