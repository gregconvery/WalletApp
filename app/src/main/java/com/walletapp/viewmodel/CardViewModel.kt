package com.walletapp.viewmodel

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.walletapp.data.models.LoyaltyCard
import com.walletapp.data.repository.CardRepository
import dagger.hilt.android.lifecycle.HiltViewModel
import kotlinx.coroutines.flow.Flow
import kotlinx.coroutines.launch
import javax.inject.Inject

@HiltViewModel
class CardViewModel @Inject constructor(
    private val repository: CardRepository
) : ViewModel() {

    val allCards: Flow<List<LoyaltyCard>> = repository.getAllCards()

    fun getCardById(id: String): Flow<LoyaltyCard?> = repository.getCardById(id)

    fun loadCard(id: String) {
        // Card is loaded via Flow, no need to do anything special
    }

    fun addCard(card: LoyaltyCard) {
        viewModelScope.launch {
            repository.addCard(card)
        }
    }

    fun updateCard(card: LoyaltyCard) {
        viewModelScope.launch {
            repository.updateCard(card)
        }
    }

    fun deleteCard(id: String) {
        viewModelScope.launch {
            val card = repository.getCardById(id).let { flow ->
                var result: LoyaltyCard? = null
                flow.collect { result = it }
                result
            }
            card?.let { repository.deleteCard(it) }
        }
    }

    suspend fun getCardByNumber(cardNumber: String): LoyaltyCard? =
        repository.getCardByNumber(cardNumber)
}
