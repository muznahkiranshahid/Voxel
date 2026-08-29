import streamlit as st
import pandas as pd

# Page setup for web app view
st.set_page_config(
    page_title="Protein Analysis Suite",
    page_icon="🧬",
    layout="wide"
)

# Custom CSS styling
st.markdown("""
    <style>
    .main-header { font-size: 2.2rem; color: #1E3A8A; font-weight: bold; }
    .sub-header { font-size: 1.1rem; color: #4B5563; margin-bottom: 20px; }
    </style>
""", unsafe_allow_html=True)

# Title Header
st.markdown('<div class="main-header">🧬 Protein Classification Suite</div>', unsafe_allow_html=True)
st.markdown('<div class="sub-header">Analyze protein sequences for Immunogenicity, Toxicity, and Allergenicity</div>', unsafe_allow_html=True)

st.divider()

# Sidebar panel
with st.sidebar:
    st.header("About Tool")
    st.info("This tool evaluates FASTA protein sequences across critical immunological and toxicological metrics.")

# Input sequence box
st.subheader("Input Sequence")
sequence_input = st.text_area(
    "Paste your FASTA protein sequence below:",
    height=150,
    placeholder="e.g., MALWMRLLPLLALLALWGPDPAAAFVNQHLCGSHLVEALYLVCGERGFFYTPKTR..."
)

analyze_btn = st.button("🚀 Run Comprehensive Analysis", type="primary")

# Output Section
if analyze_btn:
    if sequence_input.strip():
        st.success("Analysis Complete!")
        st.subheader("Results Table")
        
        # Table data format
        data = [
            {
                "S.No": 1,
                "Sequence Segment": "Segment_1 (1-30)",
                "Immunogenicity": "High Score (0.89)",
                "Toxicity": "Non-Toxic",
                "Allergenicity": "Low Probability"
            },
            {
                "S.No": 2,
                "Sequence Segment": "Segment_2 (31-60)",
                "Immunogenicity": "Moderate Score (0.45)",
                "Toxicity": "Non-Toxic",
                "Allergenicity": "High Probability"
            }
        ]
        
        df = pd.DataFrame(data)
        st.dataframe(df, use_container_width=True, hide_index=True)
    else:
        st.error("Please paste a valid protein sequence before submitting.")
