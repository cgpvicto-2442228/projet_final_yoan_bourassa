using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

namespace SojaExiles

{
	public class opencloseDoor : MonoBehaviour
	{
		/// <summary>
        /// Alias pour accès rapide au singleton du contrôleur de jeu.
        /// </summary>
        private ControleurJeu controleurJeu;

        public Animator openandclose;
		public bool open;
		public bool verrouille;
		public bool verrouilleSortie;
		public Transform Player;

        void Start()
		{
			controleurJeu = ControleurJeu.Instance;
            open = false;
		}

		void OnMouseOver()
		{
			{
				if (Player)
				{
					if (verrouille)
					{
						verrouille = !controleurJeu.cadenasOuvert;
					}
					if (verrouilleSortie)
					{
						verrouilleSortie = !controleurJeu.fin;
					}
					float dist = Vector3.Distance(Player.position, transform.position);
					if (dist < 4 && !verrouille && !verrouilleSortie && !controleurJeu.enInteraction)
					{
						if (open == false)
						{
							if (Input.GetMouseButtonDown(0))
							{
								StartCoroutine(opening());
							}
						}
						else
						{
							if (open == true)
							{
								if (Input.GetMouseButtonDown(0))
								{
									StartCoroutine(closing());
								}
							}

						}

					}
				}

			}

		}

		IEnumerator opening()
		{
			//print("you are opening the door");
			openandclose.Play("Opening");
			open = true;
			yield return new WaitForSeconds(.5f);
		}

		IEnumerator closing()
		{
			//print("you are closing the door");
			openandclose.Play("Closing");
			open = false;
			yield return new WaitForSeconds(.5f);
		}


	}
}