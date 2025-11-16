using CTNOriginals.PlatformReplayer.Attributes.Composite;
using CTNOriginals.PlatformReplayer.Utilities;
using UnityEngine;

namespace CTNOriginals.PlatformReplayer.Managers {
	public class LevelManager : Singleton<LevelManager> {
		[ConfigGroup, SerializeField]
		private float skyRotationMult;
		[ConfigGroup, SerializeField]
		private float skyRotationStart;

		private float skyRotationRewindStart;

		[RuntimeGroup, SerializeField]
		private float skyRotation = 0;

		ReferenceManager.EGameState _gameState => ReferenceManager.Instance.GameState;

		private void Start() {
			RenderSettings.skybox.SetFloat("_Rotation", this.skyRotationStart);
		}

		private void Update() {
			this.skyRotation = Mathf.Lerp(0, 360 * this.skyRotationMult, TimeManager.Instance.Progress) + this.skyRotationStart;
			RenderSettings.skybox.SetFloat("_Rotation", this.skyRotation);
		}
	}
}
