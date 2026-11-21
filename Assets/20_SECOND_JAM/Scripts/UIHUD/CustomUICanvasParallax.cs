using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.InputSystem;

public class CustomUICanvasParallax : MMParallaxUI
{
	public override void Initialization()
	{
		foreach (ParallaxLayer layer in ParallaxLayers)
		{
            // changed start pos to anchored pos for local canvas based positioning
			layer.StartPosition = layer.Rect.anchoredPosition;
		}
	}
	protected override void MoveLayers()
	{
		switch (Mode)
		{
			case Modes.Mouse:
				#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
					_mousePosition = Mouse.current.position.ReadValue();
				#else
					_mousePosition = Input.mousePosition;
				#endif
                // normalize to 0-1 using screen size
                // recenter to -0.5, 0.5 so the layers move from start position
				_referencePosition.x = (_mousePosition.x / Screen.width) - 0.5f;
				_referencePosition.y = (_mousePosition.y / Screen.height) - 0.5f;
				break;
		}

		foreach (ParallaxLayer layer in ParallaxLayers)
		{
			if (!layer.Active) continue;

			float t = layer.Speed * SpeedMultiplier * Time.deltaTime;
			Vector2 current = layer.Rect.anchoredPosition;
			Vector2 target = layer.StartPosition + _referencePosition * (layer.Amplitude * AmplitudeMultiplier);

			_newPosition.x = Mathf.Lerp(current.x, target.x, t);
			_newPosition.y = Mathf.Lerp(current.y, target.y, t);
			layer.Rect.anchoredPosition = _newPosition;

            if (!layer.ForceZPosition) 
                continue;
            Vector3 pos = layer.Rect.localPosition;
            if (Mathf.Approximately(pos.z, layer.ForcedZPosition)) 
                continue;
            pos.z = layer.ForcedZPosition;
            layer.Rect.localPosition = pos;
        }
	}
}
