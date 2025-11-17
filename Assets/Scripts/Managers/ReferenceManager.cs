using CTNOriginals.PlatformReplayer.Player;
using CTNOriginals.PlatformReplayer.UI;
using CTNOriginals.PlatformReplayer.Utilities;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CTNOriginals.PlatformReplayer.Managers {
	public class ReferenceManager : Singleton<ReferenceManager> {
		public enum EGameState {
			Initializing,
			Playing,
			Rewinding,
			Finished,
		}

		private bool testWebBuild;
		public bool IsWebBuild;

		public EGameState GameState = EGameState.Initializing;

		public PlayerController PlayerController;
		public Transform ReplayerHolder;
		public GameObject PlayerRecordingPrefab;
		public Vector2 PlayerStartPosition;

		public AudioSource AudioSource;
		public AudioClip MusicClip;
		public AudioClip MusicClipReverse;

		public TMP_Text TimerText;
		public ScrollRect DebugPanel;
		public GameObject DebugLinePrefab;

		protected override void Awake() {
			base.Awake();
			if (!Application.isEditor) {
				this.testWebBuild = false;
			}
			this.IsWebBuild = this.testWebBuild || Application.platform == RuntimePlatform.WebGLPlayer;
		}

		private void Start() {
			this.PlayerStartPosition = this.PlayerController.transform.position;
		}
	}
}
