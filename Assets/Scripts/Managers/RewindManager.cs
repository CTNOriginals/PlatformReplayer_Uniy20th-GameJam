using CTNOriginals.PlatformReplayer.Attributes.Composite;
using CTNOriginals.PlatformReplayer.Player;
using CTNOriginals.PlatformReplayer.Utilities;
using Sirenix.OdinInspector;
using UnityEngine;

namespace CTNOriginals.PlatformReplayer.Managers {
	public class RewindManager : Singleton<RewindManager> {
		[ConfigGroup, InlineProperty, SerializeField]
		[Tooltip("The start and end multiplier of the time scan while rewinding.\nWhen the rewind starts, the multiplier is set to min, as the time gets closer to 0, this value is lerped towards max.")]
		private MinMax<float> rewindTimeMult;
		[ConfigGroup, SerializeField]
		private AnimationCurve rewindTimeCurve;

		[Space]
		[ConfigGroup, InlineProperty, SerializeField]
		[Tooltip("The time factor will be halved and the curve will be evaluated twice, one for down, the next for reverse up into negative pitch.")]
		private SCurveTime audioReverseCurve;
		[ConfigGroup, Range(0, 0.5f), SerializeField]
		[Tooltip("This will dictate how detauled the audio reverse is.\nif this value is 0.1f and the time factor of the curve 1.0f, the pitch will be adjusted 10 times.\nIn other words, this value is how many seconds each step takes.")]
		private float audioReverseTimeStep;
		[ConfigGroup, Range(0, -3), SerializeField]
		private float audioMaxReversePitch;

		// [FoldoutGroup("Debug"), Range(0, 100), SerializeField] private int D_index;
		// [FoldoutGroup("Debug"), Range(-1, 1), SerializeField] private int D_dir;
		// [FoldoutGroup("Debug"), ReadOnly, SerializeField] private float D_timeSteps;
		// [FoldoutGroup("Debug"), ReadOnly, SerializeField] private float D_steps;
		// [FoldoutGroup("Debug"), ReadOnly, SerializeField] private float D_prog;
		// [FoldoutGroup("Debug"), ReadOnly, SerializeField] private float D_pitch;
		// [FoldoutGroup("Debug"), ReadOnly, SerializeField] private float progress;
		// [FoldoutGroup("Debug"), ReadOnly, SerializeField] private float progressCurve;

		RecorderManager recorder => RecorderManager.Instance;
		PlayerController player => ReferenceManager.Instance.PlayerController;
		ReferenceManager.EGameState gameState => ReferenceManager.Instance.GameState;

		private void Start() {
			this.audioMaxReversePitch = (ReferenceManager.Instance.IsWebBuild) ? Mathf.Abs(this.audioMaxReversePitch) : this.audioMaxReversePitch;
		}

		private void Update() {
			if (gameState != ReferenceManager.EGameState.Playing) {
				return;
			}

			this.WhilePlaying();
		}
		private void FixedUpdate() {
			if (gameState != ReferenceManager.EGameState.Rewinding) {
				return;
			}

			this.WhileRewinding();
		}

		private void WhilePlaying() {
			if (Input.GetKeyDown(KeyCode.R)) {
				this.DoRewind();
			}
		}

		[FoldoutGroup("Debug"), Range(0, 1000), SerializeField]
		private int totalFrames;

		[FoldoutGroup("Debug"), PropertyRange(0, "@Mathf.Max(totalFrames, currentFrame)"), SerializeField]
		//? Note that current frame will go from 0 to total,
		//? but the index is calculated by doing: totalFrames - currentFrame.
		//? This is to account for time going backwards
		private int currentFrame;
		
		[Space]
		[FoldoutGroup("Debug"), ReadOnly, Range(0, 1), SerializeField] private float progress;
		[FoldoutGroup("Debug"), ReadOnly, Range(0, 1), SerializeField] private float progressCurve;
		[FoldoutGroup("Debug"), ReadOnly, PropertyRange("@rewindTimeMult.Min", "@rewindTimeMult.Max"), SerializeField] private float timeScale;
		
		public void DoRewind() {
			ReferenceManager.Instance.GameState = ReferenceManager.EGameState.Rewinding;

			player.gameObject.SetActive(false);
			recorder.CreateReplayer();

			this.totalFrames = recorder.Current.Positions.Count;
			this.currentFrame = 0;
			this.timeScale = this.rewindTimeMult.Min;
		}

		private void CalculateState() {
			//* current / (total / 100) / 100
			this.progress = currentFrame / (this.totalFrames * 0.01f) * 0.01f;
			this.progressCurve = this.rewindTimeCurve.Evaluate(this.progress);
			this.timeScale = Mathf.Lerp(this.rewindTimeMult.Min, this.rewindTimeMult.Max, this.progressCurve);
		}
		
		private void WhileRewinding() {
			this.CalculateState();

			this.currentFrame += (int)this.timeScale;
			//? Invert current frame to account for time going backwards
			int posIndex = this.totalFrames - Mathf.Clamp(this.currentFrame, 0, this.totalFrames);

			recorder.SetAllReplayerPositionsByIndex(posIndex);

			TimeManager.Instance.SetTimerPercentage(progress);
			
			if (this.currentFrame >= this.totalFrames) {
				player.gameObject.SetActive(true);
				recorder.Replay();
			}
		}

		// private float GetPitch(int step, int dir) {
		// 	D_steps = this.audioReverseTimeStep * step;
		// 	D_prog = (this.audioReverseCurve.TimeFactor / 100) * D_steps * 100;
		// 	D_pitch = (this.audioReverseCurve.GetValue(D_prog) * dir);

		// 	if (ReferenceManager.Instance.IsWebBuild) {
		// 		D_pitch = Mathf.Clamp01(D_pitch);
		// 	}

		// 	return D_pitch;
		// }

		private void OnValidate() {
			// this.GetPitch(D_index, D_dir);
			this.CalculateState();
		}
	}
}
